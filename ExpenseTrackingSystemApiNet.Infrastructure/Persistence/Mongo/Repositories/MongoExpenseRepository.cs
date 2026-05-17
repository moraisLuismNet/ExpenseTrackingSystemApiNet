using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;

public class MongoExpenseRepository : IExpenseRepository
{
    private readonly MongoDbContext _context;

    public MongoExpenseRepository(MongoDbContext context) => _context = context;

    public async Task<Expense?> GetByIdAsync(Guid id) =>
        await _context.Expenses.Find(e => e.Id == id).FirstOrDefaultAsync();

    public async Task<IEnumerable<Expense>> GetAllAsync(string userEmail) =>
        await _context.Expenses.Find(e => e.UserEmail == userEmail).SortByDescending(e => e.Date).ToListAsync();

    public async Task<IEnumerable<Expense>> GetByCategoryAsync(string userEmail, int categoryId) =>
        await _context.Expenses.Find(e => e.UserEmail == userEmail && e.CategoryId == categoryId).SortByDescending(e => e.Date).ToListAsync();

    public async Task<IEnumerable<Expense>> GetByMonthAsync(string userEmail, int month, int year) =>
        await _context.Expenses.Find(e => e.UserEmail == userEmail && e.Date.Month == month && e.Date.Year == year).SortByDescending(e => e.Date).ToListAsync();

    public async Task<Expense> AddAsync(Expense expense)
    {
        await _context.Expenses.InsertOneAsync(expense);
        return expense;
    }

    public async Task UpdateAsync(Expense expense) =>
        await _context.Expenses.ReplaceOneAsync(e => e.Id == expense.Id, expense);

    public async Task DeleteAsync(Expense expense) =>
        await _context.Expenses.DeleteOneAsync(e => e.Id == expense.Id);

    public async Task<decimal> GetTotalByMonthAsync(string userEmail, int month, int year)
    {
        var expenses = await _context.Expenses.Find(e => e.UserEmail == userEmail && e.Date.Month == month && e.Date.Year == year).ToListAsync();
        return expenses.Sum(e => e.Amount);
    }

    public async Task<decimal> GetTotalByMonthAndCategoryAsync(string userEmail, int categoryId, int month, int year)
    {
        var expenses = await _context.Expenses.Find(e => e.UserEmail == userEmail && e.CategoryId == categoryId && e.Date.Month == month && e.Date.Year == year).ToListAsync();
        return expenses.Sum(e => e.Amount);
    }

    public async Task<IEnumerable<Expense>> GetFilteredAsync(string userEmail, int? month, int? year, int? categoryId, string? search, int page, int pageSize)
    {
        var filter = Builders<Expense>.Filter.Eq(e => e.UserEmail, userEmail);

        if (month.HasValue && year.HasValue)
            filter &= Builders<Expense>.Filter.Eq(e => e.Date.Month, month.Value) & Builders<Expense>.Filter.Eq(e => e.Date.Year, year.Value);

        if (categoryId.HasValue)
            filter &= Builders<Expense>.Filter.Eq(e => e.CategoryId, categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            filter &= Builders<Expense>.Filter.Regex(e => e.Description, new MongoDB.Bson.BsonRegularExpression(search, "i"));

        return await _context.Expenses.Find(filter).SortByDescending(e => e.Date).Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
    }

    public async Task<int> GetCountAsync(string userEmail, int? month, int? year, int? categoryId, string? search)
    {
        var filter = Builders<Expense>.Filter.Eq(e => e.UserEmail, userEmail);

        if (month.HasValue && year.HasValue)
            filter &= Builders<Expense>.Filter.Eq(e => e.Date.Month, month.Value) & Builders<Expense>.Filter.Eq(e => e.Date.Year, year.Value);

        if (categoryId.HasValue)
            filter &= Builders<Expense>.Filter.Eq(e => e.CategoryId, categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            filter &= Builders<Expense>.Filter.Regex(e => e.Description, new MongoDB.Bson.BsonRegularExpression(search, "i"));

        return (int)await _context.Expenses.CountDocumentsAsync(filter);
    }

    public async Task<IEnumerable<(int Month, int Year)>> GetMonthsAsync(string userEmail)
    {
        var expenses = await _context.Expenses.Find(e => e.UserEmail == userEmail)
            .Project(e => new { e.Date.Month, e.Date.Year })
            .ToListAsync();

        return expenses
            .Distinct()
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .Select(x => (x.Month, x.Year));
    }
}
