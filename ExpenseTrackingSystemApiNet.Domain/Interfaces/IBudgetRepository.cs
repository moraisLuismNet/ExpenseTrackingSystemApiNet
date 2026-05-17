using ExpenseTrackingSystemApiNet.Domain.Entities;

namespace ExpenseTrackingSystemApiNet.Domain.Interfaces;

public interface IBudgetRepository
{
    Task<Budget?> GetByIdAsync(string userEmail, string monthYear);
    Task<Budget?> GetByUserMonthYearAsync(string userEmail, int month, int year);
    Task<IEnumerable<Budget>> GetByUserAsync(string userEmail);
    Task<Budget> AddAsync(Budget budget);
    Task UpdateAsync(Budget budget);
    Task DeleteAsync(Budget budget);
}
