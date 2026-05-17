using System.Security.Claims;
using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackingSystemApiNet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService) => _expenseService = expenseService;

    private string UserEmail => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? month = null, [FromQuery] int? year = null, [FromQuery] int? categoryId = null, [FromQuery] string? search = null)
    {
        var result = await _expenseService.GetAllAsync(UserEmail, page, pageSize, month, year, categoryId, search);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _expenseService.GetByIdAsync(id, UserEmail);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseDto dto)
    {
        var result = await _expenseService.CreateAsync(dto, UserEmail);
        return result.Success ? CreatedAtAction(nameof(GetById), new { id = ((ExpenseDto?)result.Data)?.Id }, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseDto dto)
    {
        var result = await _expenseService.UpdateAsync(id, dto, UserEmail);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _expenseService.DeleteAsync(id, UserEmail);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _expenseService.GetSummaryAsync(UserEmail);
        return Ok(result);
    }

    [HttpGet("summary/{month:int}/{year:int}")]
    public async Task<IActionResult> GetMonthlySummary(int month, int year)
    {
        var result = await _expenseService.GetMonthlySummaryAsync(UserEmail, month, year);
        return Ok(result);
    }

    [HttpGet("months")]
    public async Task<IActionResult> GetMonths()
    {
        var result = await _expenseService.GetMonthsAsync(UserEmail);
        return Ok(result);
    }
}
