using AutoMapper;
using ExpenseTrackingSystemApiNet.Application.DTOs.Budget;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Helpers;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;

namespace ExpenseTrackingSystemApiNet.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;
    private readonly IUnitOfWork _unitOfWork;

    public BudgetService(
        IBudgetRepository budgetRepository,
        IExpenseRepository expenseRepository,
        IMapper mapper,
        IAuditService auditService,
        IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _expenseRepository = expenseRepository;
        _mapper = mapper;
        _auditService = auditService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<BudgetDto>> GetByIdAsync(string monthYear, string userEmail)
    {
        var budget = await _budgetRepository.GetByIdAsync(userEmail, monthYear);
        if (budget == null)
            return ApiResponse<BudgetDto>.Fail("Budget not found");

        var dto = await MapToDto(budget, userEmail);
        return ApiResponse<BudgetDto>.Ok(dto);
    }

    public async Task<ApiResponse<IEnumerable<BudgetDto>>> GetByUserAsync(string userEmail)
    {
        var budgets = await _budgetRepository.GetByUserAsync(userEmail);
        var dtos = new List<BudgetDto>();
        foreach (var budget in budgets)
        {
            dtos.Add(await MapToDto(budget, userEmail));
        }
        return ApiResponse<IEnumerable<BudgetDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<BudgetDto>> CreateAsync(CreateBudgetDto dto, string userEmail)
    {
        ResolveMonthYear(dto);
        var existing = await _budgetRepository.GetByUserMonthYearAsync(userEmail, dto.Month, dto.Year);
        if (existing != null)
            return ApiResponse<BudgetDto>.Fail("A budget for this period already exists");

        var budget = _mapper.Map<Budget>(dto);
        budget.MonthYear = BudgetKeyHelper.Generate(dto.Month, dto.Year);
        budget.UserEmail = userEmail;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _budgetRepository.AddAsync(budget);
            await _auditService.LogCreateAsync(budget, userEmail);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var result = await MapToDto(budget, userEmail);
            return ApiResponse<BudgetDto>.Ok(result, "Budget created successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<BudgetDto>> UpdateAsync(string monthYear, UpdateBudgetDto dto, string userEmail)
    {
        ResolveMonthYear(dto);
        var budget = await _budgetRepository.GetByIdAsync(userEmail, monthYear);
        if (budget == null)
            return ApiResponse<BudgetDto>.Fail("Budget not found");

        var oldBudget = new Budget
        {
            MonthYear = budget.MonthYear,
            Amount = budget.Amount,
            Month = budget.Month,
            Year = budget.Year,
            UserEmail = budget.UserEmail
        };

        _mapper.Map(dto, budget);
        budget.MonthYear = BudgetKeyHelper.Generate(dto.Month, dto.Year);

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _budgetRepository.UpdateAsync(budget);
            await _auditService.LogUpdateAsync(oldBudget, budget, userEmail);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var result = await MapToDto(budget, userEmail);
            return ApiResponse<BudgetDto>.Ok(result, "Budget updated successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<object>> DeleteAsync(string monthYear, string userEmail)
    {
        var budget = await _budgetRepository.GetByIdAsync(userEmail, monthYear);
        if (budget == null)
            return ApiResponse<object>.Fail("Budget not found");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _auditService.LogDeleteAsync(budget, userEmail);
            await _budgetRepository.DeleteAsync(budget);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return ApiResponse<object>.Ok(new { }, "Budget deleted successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<BudgetDto>> GetCurrentMonthBudgetAsync(string userEmail)
    {
        var now = DateTime.UtcNow;
        var budget = await _budgetRepository.GetByUserMonthYearAsync(userEmail, now.Month, now.Year);
        if (budget == null)
            return ApiResponse<BudgetDto>.Fail("No budget set for current month");

        var dto = await MapToDto(budget, userEmail);
        return ApiResponse<BudgetDto>.Ok(dto);
    }

    private static void ResolveMonthYear(CreateBudgetDto dto)
    {
        var now = DateTime.UtcNow;
        if (dto.Month <= 0) dto.Month = now.Month;
        if (dto.Year <= 0) dto.Year = now.Year;
    }

    private static void ResolveMonthYear(UpdateBudgetDto dto)
    {
        var now = DateTime.UtcNow;
        if (dto.Month <= 0) dto.Month = now.Month;
        if (dto.Year <= 0) dto.Year = now.Year;
    }

    private async Task<BudgetDto> MapToDto(Budget budget, string userEmail)
    {
        var dto = _mapper.Map<BudgetDto>(budget);
        var totalSpent = await _expenseRepository.GetTotalByMonthAsync(userEmail, budget.Month, budget.Year);
        dto.SpentAmount = totalSpent;
        dto.RemainingAmount = budget.Amount - totalSpent;
        dto.IsOverBudget = totalSpent > budget.Amount;
        dto.Total = budget.Amount - totalSpent;
        dto.PercentSpent = budget.Amount > 0 ? Math.Round((totalSpent / budget.Amount) * 100, 2) : 0;
        dto.PercentPending = budget.Amount > 0 ? Math.Round(100 - dto.PercentSpent, 2) : 0;
        return dto;
    }
}
