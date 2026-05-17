using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;

public class MongoCategoryRepository : ICategoryRepository
{
    private readonly MongoDbContext _context;

    public MongoCategoryRepository(MongoDbContext context) => _context = context;

    public async Task<Category?> GetByIdAsync(int id) =>
        await _context.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task<IEnumerable<Category>> GetAllAsync(string userEmail) =>
        await _context.Categories.Find(c => c.UserEmail == userEmail).SortBy(c => c.Name).ToListAsync();

    public async Task<Category> AddAsync(Category category)
    {
        await _context.Categories.InsertOneAsync(category);
        return category;
    }

    public async Task UpdateAsync(Category category) =>
        await _context.Categories.ReplaceOneAsync(c => c.Id == category.Id, category);

    public async Task DeleteAsync(Category category) =>
        await _context.Categories.DeleteOneAsync(c => c.Id == category.Id);

    public async Task<bool> ExistsByNameAsync(string name, string userEmail) =>
        await _context.Categories.Find(c => c.UserEmail == userEmail && c.Name.ToLower() == name.ToLower()).AnyAsync();
}
