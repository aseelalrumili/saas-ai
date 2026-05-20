using JamiyatiSaaS.Domain.Enums;

namespace JamiyatiSaaS.Domain.Entities;

public class ApplicationUser : BaseEntity
{
    public int TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Supervisor? Supervisor { get; set; }
    public Driver? Driver { get; set; }
}
