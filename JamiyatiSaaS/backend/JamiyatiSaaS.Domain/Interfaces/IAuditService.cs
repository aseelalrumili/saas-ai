namespace JamiyatiSaaS.Domain.Interfaces;

public interface IAuditService
{
    Task LogAsync(string action, string entityType, int entityId, string? oldValues, string? newValues);
}
