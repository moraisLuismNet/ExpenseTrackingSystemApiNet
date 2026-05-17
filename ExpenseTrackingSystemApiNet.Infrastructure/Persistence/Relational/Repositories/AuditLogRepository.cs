using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _context;

    public AuditLogRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(AuditLog auditLog) =>
        await _context.AuditLogs.AddAsync(auditLog);

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, string entityId) =>
        await _context.AuditLogs.Where(a => a.EntityName == entityName && a.EntityId == entityId).OrderByDescending(a => a.CreatedAt).ToListAsync();

    public async Task<IEnumerable<AuditLog>> GetAllAsync(int page, int pageSize) =>
        await _context.AuditLogs.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
}
