using System.Security.Claims;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackingSystemApiNet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExportController : ControllerBase
{
    private readonly IExportService _exportService;

    public ExportController(IExportService exportService) => _exportService = exportService;

    private string UserEmail => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] int? month = null, [FromQuery] int? year = null, [FromQuery] int? categoryId = null)
    {
        var data = await _exportService.ExportToCsvAsync(UserEmail, month, year, categoryId);
        return File(data, "text/csv", $"expenses_{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet("pdf")]
    public async Task<IActionResult> ExportPdf([FromQuery] int? month = null, [FromQuery] int? year = null, [FromQuery] int? categoryId = null)
    {
        var data = await _exportService.ExportToPdfAsync(UserEmail, month, year, categoryId);
        return File(data, "application/pdf", $"expenses_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }
}
