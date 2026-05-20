namespace JamiyatiSaaS.Domain.Entities;

public class Donor : BaseEntity
{
    public int TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsAnonymous { get; set; }
    public int? AssociatedUserId { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public ApplicationUser? AssociatedUser { get; set; }
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
