using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Repositories;

public class BudgetRepository : IBudgetRepository
{
    private readonly AppDbContext _context;

    public BudgetRepository(AppDbContext context) => _context = context;

    public async Task<Budget?> GetByIdAsync(string userEmail, string monthYear) =>
        await _context.Budgets.FirstOrDefaultAsync(b => b.UserEmail == userEmail && b.MonthYear == monthYear);

    public async Task<Budget?> GetByUserMonthYearAsync(string userEmail, int month, int year) =>
        await _context.Budgets
            .FirstOrDefaultAsync(b => b.UserEmail == userEmail && b.Month == month && b.Year == year);

    public async Task<IEnumerable<Budget>> GetByUserAsync(string userEmail) =>
        await _context.Budgets.Where(b => b.UserEmail == userEmail).OrderByDescending(b => b.Year).ThenByDescending(b => b.Month).ToListAsync();

    public async Task<Budget> AddAsync(Budget budget)
    {
        await _context.Budgets.AddAsync(budget);
        return budget;
    }

    public Task UpdateAsync(Budget budget)
    {
        _context.Budgets.Update(budget);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Budget budget)
    {
        _context.Budgets.Remove(budget);
        return Task.CompletedTask;
    }
}
