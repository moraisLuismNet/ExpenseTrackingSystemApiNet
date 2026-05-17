using System.Security.Claims;
using ExpenseTrackingSystemApiNet.Application.DTOs.Budget;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackingSystemApiNet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService) => _budgetService = budgetService;

    private string UserEmail => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _budgetService.GetByUserAsync(UserEmail);
        return Ok(result);
    }

    [HttpGet("{monthYear}")]
    public async Task<IActionResult> GetById(string monthYear)
    {
        var result = await _budgetService.GetByIdAsync(monthYear, UserEmail);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentMonth()
    {
        var result = await _budgetService.GetCurrentMonthBudgetAsync(UserEmail);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBudgetDto dto)
    {
        var result = await _budgetService.CreateAsync(dto, UserEmail);
        return result.Success ? CreatedAtAction(nameof(GetById), new { monthYear = ((BudgetDto?)result.Data)?.MonthYear }, result) : BadRequest(result);
    }

    [HttpPut("{monthYear}")]
    public async Task<IActionResult> Update(string monthYear, [FromBody] UpdateBudgetDto dto)
    {
        var result = await _budgetService.UpdateAsync(monthYear, dto, UserEmail);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{monthYear}")]
    public async Task<IActionResult> Delete(string monthYear)
    {
        var result = await _budgetService.DeleteAsync(monthYear, UserEmail);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
