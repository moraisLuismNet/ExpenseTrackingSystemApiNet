using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using MongoDB.Driver;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;

public class MongoAuditLogRepository : IAuditLogRepository
{
    private readonly MongoDbContext _context;

    public MongoAuditLogRepository(MongoDbContext context) => _context = context;

    public async Task AddAsync(AuditLog auditLog) =>
        await _context.AuditLogs.InsertOneAsync(auditLog);

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, string entityId) =>
        await _context.AuditLogs.Find(a => a.EntityName == entityName && a.EntityId == entityId).SortByDescending(a => a.CreatedAt).ToListAsync();

    public async Task<IEnumerable<AuditLog>> GetAllAsync(int page, int pageSize) =>
        await _context.AuditLogs.Find(_ => true).SortByDescending(a => a.CreatedAt).Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
}
