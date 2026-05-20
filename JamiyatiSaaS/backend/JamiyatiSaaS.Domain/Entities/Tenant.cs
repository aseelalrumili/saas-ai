using JamiyatiSaaS.Domain.Enums;

namespace JamiyatiSaaS.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ConnectionString { get; set; }
    public string? LicenseKey { get; set; }
    public DateTime? LicenseExpiry { get; set; }

    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<Association> Associations { get; set; } = new List<Association>();
}
