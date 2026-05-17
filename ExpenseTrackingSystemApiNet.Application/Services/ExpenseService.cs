using AutoMapper;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;
using ExpenseTrackingSystemApiNet.Application.DTOs.Expense;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;

namespace ExpenseTrackingSystemApiNet.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        ICategoryRepository categoryRepository,
        IBudgetRepository budgetRepository,
        IUserRepository userRepository,
        IMapper mapper,
        IAuditService auditService,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _categoryRepository = categoryRepository;
        _budgetRepository = budgetRepository;
        _userRepository = userRepository;
        _mapper = mapper;
        _auditService = auditService;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ExpenseDto>> GetByIdAsync(Guid id, string userEmail)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense == null || expense.UserEmail != userEmail)
            return ApiResponse<ExpenseDto>.Fail("Expense not found");

        var dto = await MapToDto(expense, userEmail);
        return ApiResponse<ExpenseDto>.Ok(dto);
    }

    public async Task<ApiResponse<PagedResponse<ExpenseDto>>> GetAllAsync(
        string userEmail, int page = 1, int pageSize = 10,
        int? month = null, int? year = null, int? categoryId = null, string? search = null)
    {
        var expenses = await _expenseRepository.GetFilteredAsync(userEmail, month, year, categoryId, search, page, pageSize);
        var totalCount = await _expenseRepository.GetCountAsync(userEmail, month, year, categoryId, search);

        var dtos = await MapToDtos(expenses, userEmail);

        var response = new PagedResponse<ExpenseDto>
        {
            Items = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return ApiResponse<PagedResponse<ExpenseDto>>.Ok(response);
    }

    public async Task<ApiResponse<ExpenseDto>> CreateAsync(CreateExpenseDto dto, string userEmail)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null || category.UserEmail != userEmail)
            return ApiResponse<ExpenseDto>.Fail("Category not found");

        var expenseDate = dto.Date == default ? DateTime.UtcNow : dto.Date;
        var budget = await _budgetRepository.GetByUserMonthYearAsync(userEmail, expenseDate.Month, expenseDate.Year);
        if (budget == null)
            return ApiResponse<ExpenseDto>.Fail("No budget set for this period. Please create a budget first.");

        var expense = _mapper.Map<Expense>(dto);
        expense.Id = Guid.NewGuid();
        expense.UserEmail = userEmail;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _expenseRepository.AddAsync(expense);
            await _auditService.LogCreateAsync(expense, userEmail);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            await CheckBudgetWarning(userEmail, expense.Date.Month, expense.Date.Year);

            var dtoResult = await MapToDto(expense, userEmail);
            dtoResult.CategoryName = category.Name;
            return ApiResponse<ExpenseDto>.Ok(dtoResult, "Expense created successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<ExpenseDto>> UpdateAsync(Guid id, UpdateExpenseDto dto, string userEmail)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense == null || expense.UserEmail != userEmail)
            return ApiResponse<ExpenseDto>.Fail("Expense not found");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null || category.UserEmail != userEmail)
            return ApiResponse<ExpenseDto>.Fail("Category not found");

        var expenseDate = dto.Date == default ? DateTime.UtcNow : dto.Date;
        var budget = await _budgetRepository.GetByUserMonthYearAsync(userEmail, expenseDate.Month, expenseDate.Year);
        if (budget == null)
            return ApiResponse<ExpenseDto>.Fail("No budget set for this period.");

        var oldExpense = new Expense
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Date = expense.Date,
            CategoryId = expense.CategoryId,
            UserEmail = expense.UserEmail
        };

        _mapper.Map(dto, expense);

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _expenseRepository.UpdateAsync(expense);
            await _auditService.LogUpdateAsync(oldExpense, expense, userEmail);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var dtoResult = await MapToDto(expense, userEmail);
            dtoResult.CategoryName = category.Name;
            return ApiResponse<ExpenseDto>.Ok(dtoResult, "Expense updated successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, string userEmail)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense == null || expense.UserEmail != userEmail)
            return ApiResponse<object>.Fail("Expense not found");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _auditService.LogDeleteAsync(expense, userEmail);
            await _expenseRepository.DeleteAsync(expense);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return ApiResponse<object>.Ok(new { }, "Expense deleted successfully");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<ExpenseSummaryDto>> GetSummaryAsync(string userEmail)
    {
        var (month, year) = (DateTime.UtcNow.Month, DateTime.UtcNow.Year);
        var expenses = await _expenseRepository.GetByMonthAsync(userEmail, month, year);

        var totalAmount = expenses.Sum(e => e.Amount);
        var totalCount = expenses.Count();
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var averagePerDay = daysInMonth > 0 ? totalAmount / daysInMonth : 0;

        var byCategory = expenses
            .GroupBy(e => e.Category.Name)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var summary = new ExpenseSummaryDto
        {
            TotalAmount = totalAmount,
            TotalCount = totalCount,
            AveragePerDay = Math.Round(averagePerDay, 2),
            ByCategory = byCategory
        };

        return ApiResponse<ExpenseSummaryDto>.Ok(summary);
    }

    public async Task<ApiResponse<MonthlySummaryDto>> GetMonthlySummaryAsync(string userEmail, int month, int year)
    {
        var expenses = await _expenseRepository.GetByMonthAsync(userEmail, month, year);
        var totalAmount = expenses.Sum(e => e.Amount);
        var totalCount = expenses.Count();

        var byCategory = expenses
            .GroupBy(e => e.Category.Name)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var budget = await _budgetRepository.GetByUserMonthYearAsync(userEmail, month, year);
        decimal? budgetAmount = budget?.Amount;
        decimal? remainingBudget = budgetAmount.HasValue ? budgetAmount - totalAmount : null;
        bool isOverBudget = budgetAmount.HasValue && totalAmount > budgetAmount;

        var summary = new MonthlySummaryDto
        {
            Month = month,
            Year = year,
            TotalAmount = totalAmount,
            TotalCount = totalCount,
            BudgetAmount = budgetAmount,
            RemainingBudget = remainingBudget,
            IsOverBudget = isOverBudget,
            ByCategory = byCategory
        };

        return ApiResponse<MonthlySummaryDto>.Ok(summary);
    }

    public async Task<ApiResponse<IEnumerable<ExpenseMonthDto>>> GetMonthsAsync(string userEmail)
    {
        var months = await _expenseRepository.GetMonthsAsync(userEmail);
        var dtos = months.Select(m => new ExpenseMonthDto { Month = m.Month, Year = m.Year });
        return ApiResponse<IEnumerable<ExpenseMonthDto>>.Ok(dtos);
    }

    private async Task<ExpenseDto> MapToDto(Expense expense, string userEmail)
    {
        var dto = _mapper.Map<ExpenseDto>(expense);
        dto.CategoryName = expense.Category?.Name ?? "";
        await PopulateTotals(dto, userEmail);
        return dto;
    }

    private async Task<List<ExpenseDto>> MapToDtos(IEnumerable<Expense> expenses, string userEmail)
    {
        var dtos = _mapper.Map<List<ExpenseDto>>(expenses);
        var now = DateTime.UtcNow;
        var totalMonth = await _expenseRepository.GetTotalByMonthAsync(userEmail, now.Month, now.Year);
        var categoryTotals = new Dictionary<int, decimal>();

        foreach (var dto in dtos)
        {
            dto.TotalMonth = totalMonth;
            if (!categoryTotals.TryGetValue(dto.CategoryId, out var catTotal))
            {
                catTotal = await _expenseRepository.GetTotalByMonthAndCategoryAsync(userEmail, dto.CategoryId, now.Month, now.Year);
                categoryTotals[dto.CategoryId] = catTotal;
            }
            dto.TotalCategory = catTotal;
        }
        return dtos;
    }

    private async Task PopulateTotals(ExpenseDto dto, string userEmail)
    {
        var now = DateTime.UtcNow;
        dto.TotalMonth = await _expenseRepository.GetTotalByMonthAsync(userEmail, now.Month, now.Year);
        dto.TotalCategory = await _expenseRepository.GetTotalByMonthAndCategoryAsync(userEmail, dto.CategoryId, now.Month, now.Year);
    }

    private async Task CheckBudgetWarning(string userEmail, int month, int year)
    {
        var budget = await _budgetRepository.GetByUserMonthYearAsync(userEmail, month, year);
        if (budget == null) return;

        var totalSpent = await _expenseRepository.GetTotalByMonthAsync(userEmail, month, year);
        var percentSpent = budget.Amount > 0 ? (totalSpent / budget.Amount) * 100 : 0;
        var updated = false;

        if (percentSpent >= 100 && !budget.Warning100Sent)
        {
            await SendBudgetAlertEmailSafeAsync(userEmail, budget.Amount, totalSpent);
            budget.Warning100Sent = true;
            budget.Warning75Sent = true;
            updated = true;
        }
        else if (percentSpent >= 75 && !budget.Warning75Sent)
        {
            await SendBudgetAlertEmailSafeAsync(userEmail, budget.Amount, totalSpent);
            budget.Warning75Sent = true;
            updated = true;
        }

        if (updated)
        {
            await _budgetRepository.UpdateAsync(budget);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    private async Task SendBudgetAlertEmailSafeAsync(string userEmail, decimal budgetAmount, decimal totalSpent)
    {
        try
        {
            await _emailService.SendBudgetWarningEmailAsync(userEmail, "General", budgetAmount, totalSpent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to send budget alert email to {userEmail}: {ex.Message}");
        }
    }

}
