using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo;

public class MongoUnitOfWork : IUnitOfWork
{
    private readonly MongoDbContext _context;
    private IClientSessionHandle? _session;

    public MongoUnitOfWork(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(1);
    }

    public async Task BeginTransactionAsync()
    {
        var client = new MongoDB.Driver.MongoClient("mongodb://localhost:27017");
        _session = await client.StartSessionAsync();
        _session.StartTransaction();
    }

    public async Task CommitTransactionAsync()
    {
        if (_session != null)
        {
            await _session.CommitTransactionAsync();
            _session.Dispose();
            _session = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_session != null)
        {
            await _session.AbortTransactionAsync();
            _session.Dispose();
            _session = null;
        }
    }
}
