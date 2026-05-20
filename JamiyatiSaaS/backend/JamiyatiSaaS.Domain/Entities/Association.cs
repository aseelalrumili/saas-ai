namespace JamiyatiSaaS.Domain.Entities;

public class Association : BaseEntity
{
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<Supervisor> Supervisors { get; set; } = new List<Supervisor>();
    public ICollection<Driver> Drivers { get; set; } = new List<Driver>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
