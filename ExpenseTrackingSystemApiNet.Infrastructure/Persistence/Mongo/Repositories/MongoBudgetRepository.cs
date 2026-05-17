using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;

public class MongoBudgetRepository : IBudgetRepository
{
    private readonly MongoDbContext _context;

    public MongoBudgetRepository(MongoDbContext context) => _context = context;

    public async Task<Budget?> GetByIdAsync(string userEmail, string monthYear) =>
        await _context.Budgets.Find(b => b.UserEmail == userEmail && b.MonthYear == monthYear).FirstOrDefaultAsync();

    public async Task<Budget?> GetByUserMonthYearAsync(string userEmail, int month, int year)
    {
        var filter = Builders<Budget>.Filter.Eq(b => b.UserEmail, userEmail)
            & Builders<Budget>.Filter.Eq(b => b.Month, month)
            & Builders<Budget>.Filter.Eq(b => b.Year, year);
        return await _context.Budgets.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Budget>> GetByUserAsync(string userEmail) =>
        await _context.Budgets.Find(b => b.UserEmail == userEmail).SortByDescending(b => b.Year).ThenByDescending(b => b.Month).ToListAsync();

    public async Task<Budget> AddAsync(Budget budget)
    {
        await _context.Budgets.InsertOneAsync(budget);
        return budget;
    }

    public async Task UpdateAsync(Budget budget) =>
        await _context.Budgets.ReplaceOneAsync(b => b.UserEmail == budget.UserEmail && b.MonthYear == budget.MonthYear, budget);

    public async Task DeleteAsync(Budget budget) =>
        await _context.Budgets.DeleteOneAsync(b => b.UserEmail == budget.UserEmail && b.MonthYear == budget.MonthYear);
}
