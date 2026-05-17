using System.Text.Json;
using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Domain.Entities;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task LogAsync(string entityName, string entityId, string action, string? oldValues, string? newValues, string? changedBy)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            ChangedBy = changedBy,
            CreatedAt = DateTime.UtcNow
        };

        await _auditLogRepository.AddAsync(auditLog);
    }

    public async Task LogCreateAsync<T>(T entity, string? changedBy) where T : class
    {
        var entityName = typeof(T).Name;
        var entityId = GetEntityId(entity);
        var newValues = SerializeEntity(entity);

        await LogAsync(entityName, entityId, "Create", null, newValues, changedBy);
    }

    public async Task LogUpdateAsync<T>(T oldEntity, T newEntity, string? changedBy) where T : class
    {
        var entityName = typeof(T).Name;
        var entityId = GetEntityId(newEntity);
        var oldValues = SerializeEntity(oldEntity);
        var newValues = SerializeEntity(newEntity);

        await LogAsync(entityName, entityId, "Update", oldValues, newValues, changedBy);
    }

    public async Task LogDeleteAsync<T>(T entity, string? changedBy) where T : class
    {
        var entityName = typeof(T).Name;
        var entityId = GetEntityId(entity);
        var oldValues = SerializeEntity(entity);

        await LogAsync(entityName, entityId, "Delete", oldValues, null, changedBy);
    }

    private static string GetEntityId<T>(T entity) where T : class
    {
        var idProp = typeof(T).GetProperty("Id");
        if (idProp != null)
        {
            var value = idProp.GetValue(entity);
            if (value != null) return value.ToString()!;
        }
        var emailProp = typeof(T).GetProperty("Email");
        if (emailProp != null)
        {
            var value = emailProp.GetValue(entity);
            if (value != null) return value.ToString()!;
        }
        return "unknown";
    }

    private static string SerializeEntity<T>(T entity) where T : class
    {
        return JsonSerializer.Serialize(entity, new JsonSerializerOptions
        {
            WriteIndented = false,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        });
    }
}
