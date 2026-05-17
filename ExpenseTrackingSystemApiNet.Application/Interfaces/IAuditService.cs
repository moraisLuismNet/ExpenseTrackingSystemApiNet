using ExpenseTrackingSystemApiNet.Domain.Entities;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string entityName, string entityId, string action, string? oldValues, string? newValues, string? changedBy);
    Task LogCreateAsync<T>(T entity, string? changedBy) where T : class;
    Task LogUpdateAsync<T>(T oldEntity, T newEntity, string? changedBy) where T : class;
    Task LogDeleteAsync<T>(T entity, string? changedBy) where T : class;
}
