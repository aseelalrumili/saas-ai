namespace JamiyatiSaaS.Domain.Entities;

public class Report : BaseEntity
{
    public int TenantId { get; set; }
    public int? AssociationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public string? Parameters { get; set; }
    public string? ResultData { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public int GeneratedByUserId { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Association? Association { get; set; }
    public ApplicationUser GeneratedByUser { get; set; } = null!;
}
