using ExpenseTrackingSystemApiNet.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
        var databaseName = configuration["MongoDbSettings:DatabaseName"] ?? "ExpenseTrackingDb";
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);

        ConfigureIndexes();
    }

    public IMongoCollection<Expense> Expenses => _database.GetCollection<Expense>("Expenses");
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Categories");
    public IMongoCollection<Budget> Budgets => _database.GetCollection<Budget>("Budgets");
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>("AuditLogs");

    private void ConfigureIndexes()
    {
        Expenses.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Expense>(Builders<Expense>.IndexKeys.Ascending(e => e.UserEmail)),
            new CreateIndexModel<Expense>(Builders<Expense>.IndexKeys.Ascending(e => e.CategoryId)),
            new CreateIndexModel<Expense>(Builders<Expense>.IndexKeys.Ascending(e => e.Date)),
            new CreateIndexModel<Expense>(Builders<Expense>.IndexKeys.Ascending(e => e.UserEmail).Ascending(e => e.Date))
        });

        Categories.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Category>(Builders<Category>.IndexKeys.Ascending(c => c.UserEmail).Ascending(c => c.Name), new CreateIndexOptions { Unique = true })
        });

        Budgets.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<Budget>(Builders<Budget>.IndexKeys.Ascending(b => b.UserEmail).Ascending(b => b.Month).Ascending(b => b.Year))
        });

        Users.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<User>(Builders<User>.IndexKeys.Ascending(u => u.Email), new CreateIndexOptions { Unique = true })
        });

        AuditLogs.Indexes.CreateMany(new[]
        {
            new CreateIndexModel<AuditLog>(Builders<AuditLog>.IndexKeys.Ascending(a => a.EntityName).Ascending(a => a.EntityId)),
            new CreateIndexModel<AuditLog>(Builders<AuditLog>.IndexKeys.Ascending(a => a.CreatedAt))
        });
    }
}
