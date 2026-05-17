using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _context;

    public ExpenseRepository(AppDbContext context) => _context = context;

    public async Task<Expense?> GetByIdAsync(Guid id) =>
        await _context.Expenses.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<Expense>> GetAllAsync(string userEmail) =>
        await _context.Expenses.Include(e => e.Category).Where(e => e.UserEmail == userEmail).OrderByDescending(e => e.Date).ToListAsync();

    public async Task<IEnumerable<Expense>> GetByCategoryAsync(string userEmail, int categoryId) =>
        await _context.Expenses.Include(e => e.Category).Where(e => e.UserEmail == userEmail && e.CategoryId == categoryId).OrderByDescending(e => e.Date).ToListAsync();

    public async Task<IEnumerable<Expense>> GetByMonthAsync(string userEmail, int month, int year) =>
        await _context.Expenses.Include(e => e.Category).Where(e => e.UserEmail == userEmail && e.Date.Month == month && e.Date.Year == year).OrderByDescending(e => e.Date).ToListAsync();

    public async Task<Expense> AddAsync(Expense expense)
    {
        await _context.Expenses.AddAsync(expense);
        return expense;
    }

    public Task UpdateAsync(Expense expense)
    {
        _context.Expenses.Update(expense);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Expense expense)
    {
        _context.Expenses.Remove(expense);
        return Task.CompletedTask;
    }

    public async Task<decimal> GetTotalByMonthAsync(string userEmail, int month, int year) =>
        await _context.Expenses.Where(e => e.UserEmail == userEmail && e.Date.Month == month && e.Date.Year == year).SumAsync(e => e.Amount);

    public async Task<decimal> GetTotalByMonthAndCategoryAsync(string userEmail, int categoryId, int month, int year) =>
        await _context.Expenses.Where(e => e.UserEmail == userEmail && e.CategoryId == categoryId && e.Date.Month == month && e.Date.Year == year).SumAsync(e => e.Amount);

    public async Task<IEnumerable<Expense>> GetFilteredAsync(string userEmail, int? month, int? year, int? categoryId, string? search, int page, int pageSize)
    {
        var query = _context.Expenses.Include(e => e.Category).Where(e => e.UserEmail == userEmail).AsQueryable();

        if (month.HasValue && year.HasValue)
            query = query.Where(e => e.Date.Month == month.Value && e.Date.Year == year.Value);

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Description.Contains(search));

        return await query.OrderByDescending(e => e.Date).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    }

    public async Task<int> GetCountAsync(string userEmail, int? month, int? year, int? categoryId, string? search)
    {
        var query = _context.Expenses.Where(e => e.UserEmail == userEmail).AsQueryable();

        if (month.HasValue && year.HasValue)
            query = query.Where(e => e.Date.Month == month.Value && e.Date.Year == year.Value);

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Description.Contains(search));

        return await query.CountAsync();
    }

    public async Task<IEnumerable<(int Month, int Year)>> GetMonthsAsync(string userEmail)
    {
        var months = await _context.Expenses
            .Where(e => e.UserEmail == userEmail)
            .Select(e => new { e.Date.Month, e.Date.Year })
            .Distinct()
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToListAsync();

        return months.Select(x => (x.Month, x.Year));
    }
}
