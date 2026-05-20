namespace JamiyatiSaaS.Domain.Entities;

public class AuditLog : BaseEntity
{
    public int TenantId { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public ApplicationUser? User { get; set; }
}
