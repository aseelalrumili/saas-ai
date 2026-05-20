namespace JamiyatiSaaS.Domain.Entities;

public class Supervisor : BaseEntity
{
    public int UserId { get; set; }
    public int AssociationId { get; set; }
    public string? Position { get; set; }
    public bool IsPrimary { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Association Association { get; set; } = null!;
}
