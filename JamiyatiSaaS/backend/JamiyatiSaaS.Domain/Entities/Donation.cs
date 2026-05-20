using JamiyatiSaaS.Domain.Enums;

namespace JamiyatiSaaS.Domain.Entities;

public class Donation : BaseEntity
{
    public int TenantId { get; set; }
    public int AssociationId { get; set; }
    public int DonorId { get; set; }
    public int? DriverId { get; set; }
    public DonationCategory Category { get; set; }
    public DonationStatus Status { get; set; } = DonationStatus.Pending;
    public decimal? Amount { get; set; }
    public string? Description { get; set; }
    public DateTime DonationDate { get; set; } = DateTime.UtcNow;
    public DateTime? CollectionDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? Notes { get; set; }
    public string? ReceiptNumber { get; set; }
    public int? CreatedByUserId { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Association Association { get; set; } = null!;
    public Donor Donor { get; set; } = null!;
    public Driver? Driver { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
    public ICollection<DonationItem> Items { get; set; } = new List<DonationItem>();
}
