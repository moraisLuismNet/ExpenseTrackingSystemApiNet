using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private static readonly string? _template;

    static EmailService()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().FirstOrDefault(n => n.Contains("BudgetWarning"));
        if (name != null)
        {
            using var stream = assembly.GetManifestResourceStream(name);
            using var reader = new StreamReader(stream!);
            _template = reader.ReadToEnd();
        }
    }

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendBudgetWarningEmailAsync(string to, string categoryName, decimal budgetAmount, decimal totalSpent)
    {
        var overspent = Math.Max(0, totalSpent - budgetAmount);
        var body = (_template ?? GetFallbackTemplate())
            .Replace("{CategoryName}", categoryName)
            .Replace("{BudgetAmount}", $"${budgetAmount:F2}")
            .Replace("{TotalSpent}", $"${totalSpent:F2}")
            .Replace("{OverspentBy}", $"${overspent:F2}")
            .Replace("{DashboardUrl}", "");

        await SendEmailAsync(to, $"Budget Warning - {categoryName}", body);
    }

    private static string GetFallbackTemplate()
    {
        return $@"<h2>Budget Warning</h2>
<p>You have exceeded your budget for <strong>{"{CategoryName}"}</strong>.</p>
<p>Budget: {"{BudgetAmount}"}</p>
<p>Spent: {"{TotalSpent}"}</p>
<p>Overspent by: {"{OverspentBy}"}</p>
<p>Please review your expenses.</p>";
    }

    private async Task SendEmailAsync(string to, string subject, string htmlBody)
    {
        var emailSettings = _configuration.GetSection("Brevo");
        var apiKey = emailSettings["ApiKey"];
        var fromEmail = emailSettings["FromEmail"];
        var fromName = emailSettings["FromName"] ?? "Expense Tracking System";

        var payload = new
        {
            sender = new { name = fromName, email = fromEmail },
            to = new[] { new { email = to } },
            subject,
            htmlContent = htmlBody
        };

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("api-key", apiKey);

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("https://api.brevo.com/v3/smtp/email", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Brevo API error: {response.StatusCode} - {error}");
        }
    }
}
