using ExpenseTrackingSystemApiNet.Domain.Entities;

namespace ExpenseTrackingSystemApiNet.Domain.Interfaces;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id);
    Task<IEnumerable<Expense>> GetAllAsync(string userEmail);
    Task<IEnumerable<Expense>> GetByCategoryAsync(string userEmail, int categoryId);
    Task<IEnumerable<Expense>> GetByMonthAsync(string userEmail, int month, int year);
    Task<Expense> AddAsync(Expense expense);
    Task UpdateAsync(Expense expense);
    Task DeleteAsync(Expense expense);
    Task<decimal> GetTotalByMonthAsync(string userEmail, int month, int year);
    Task<decimal> GetTotalByMonthAndCategoryAsync(string userEmail, int categoryId, int month, int year);
    Task<IEnumerable<Expense>> GetFilteredAsync(string userEmail, int? month, int? year, int? categoryId, string? search, int page, int pageSize);
    Task<int> GetCountAsync(string userEmail, int? month, int? year, int? categoryId, string? search);
    Task<IEnumerable<(int Month, int Year)>> GetMonthsAsync(string userEmail);
}
