using JamiyatiSaaS.Domain.Enums;

namespace JamiyatiSaaS.Domain.Entities;

public class Notification : BaseEntity
{
    public int TenantId { get; set; }
    public int? UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public bool IsRead { get; set; }
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public ApplicationUser? User { get; set; }
}
