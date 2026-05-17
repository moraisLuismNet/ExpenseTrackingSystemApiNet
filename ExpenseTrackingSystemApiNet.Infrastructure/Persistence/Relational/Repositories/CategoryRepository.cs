using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context) => _context = context;

    public async Task<Category?> GetByIdAsync(int id) =>
        await _context.Categories.FindAsync(id);

    public async Task<IEnumerable<Category>> GetAllAsync(string userEmail) =>
        await _context.Categories.Where(c => c.UserEmail == userEmail).OrderBy(c => c.Name).ToListAsync();

    public async Task<Category> AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        return category;
    }

    public Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsByNameAsync(string name, string userEmail) =>
        await _context.Categories.AnyAsync(c => c.UserEmail == userEmail && c.Name.ToLower() == name.ToLower());
}
