namespace JamiyatiSaaS.Domain.Entities;

public class DonationItem : BaseEntity
{
    public int DonationId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? EstimatedValue { get; set; }

    public Donation Donation { get; set; } = null!;
}
