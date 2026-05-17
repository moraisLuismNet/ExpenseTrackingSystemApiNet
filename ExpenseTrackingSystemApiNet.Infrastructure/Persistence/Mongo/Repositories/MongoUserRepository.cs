using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;

public class MongoUserRepository : IUserRepository
{
    private readonly MongoDbContext _context;

    public MongoUserRepository(MongoDbContext context) => _context = context;

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<User> AddAsync(User user)
    {
        await _context.Users.InsertOneAsync(user);
        return user;
    }

    public async Task UpdateAsync(User user) =>
        await _context.Users.ReplaceOneAsync(u => u.Email == user.Email, user);

    public async Task<bool> EmailExistsAsync(string email) =>
        await _context.Users.Find(u => u.Email == email).AnyAsync();
}
