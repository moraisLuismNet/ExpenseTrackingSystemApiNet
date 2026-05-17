using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;

namespace ExpenseTrackingSystemApiNet.Api.Middlewares;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ConcurrentDictionary<string, RateLimitEntry> _clients = new();
    private readonly int _maxRequests;
    private readonly TimeSpan _window;

    public RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        var rateLimitConfig = configuration.GetSection("RateLimiting");
        _maxRequests = int.Parse(rateLimitConfig["MaxRequests"] ?? "100");
        _window = TimeSpan.FromMinutes(int.Parse(rateLimitConfig["WindowInMinutes"] ?? "1"));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTime.UtcNow;

        var entry = _clients.GetOrAdd(clientIp, _ => new RateLimitEntry { Count = 0, ResetAt = now.Add(_window) });

        lock (entry)
        {
            if (now >= entry.ResetAt)
            {
                entry.Count = 0;
                entry.ResetAt = now.Add(_window);
            }

            entry.Count++;

            if (entry.Count > _maxRequests)
            {
                var response = ApiResponse<object>.Fail("Rate limit exceeded. Try again later.");
                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.ContentType = "application/json";
                context.Response.Headers["Retry-After"] = entry.ResetAt.Subtract(now).Seconds.ToString();
                context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
                return;
            }
        }

        await _next(context);
    }

    private class RateLimitEntry
    {
        public int Count { get; set; }
        public DateTime ResetAt { get; set; }
    }
}
