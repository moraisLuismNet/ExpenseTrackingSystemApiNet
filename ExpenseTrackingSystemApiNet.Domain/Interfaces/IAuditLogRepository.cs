using ExpenseTrackingSystemApiNet.Domain.Entities;

namespace ExpenseTrackingSystemApiNet.Domain.Interfaces;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog);
    Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, string entityId);
    Task<IEnumerable<AuditLog>> GetAllAsync(int page, int pageSize);
}
