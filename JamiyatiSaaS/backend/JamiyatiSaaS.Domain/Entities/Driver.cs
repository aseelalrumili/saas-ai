namespace JamiyatiSaaS.Domain.Entities;

public class Driver : BaseEntity
{
    public int UserId { get; set; }
    public int AssociationId { get; set; }
    public string? LicenseNumber { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleModel { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ApplicationUser User { get; set; } = null!;
    public Association Association { get; set; } = null!;
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
