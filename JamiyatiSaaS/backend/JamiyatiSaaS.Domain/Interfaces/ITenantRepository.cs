using JamiyatiSaaS.Domain.Entities;

namespace JamiyatiSaaS.Domain.Interfaces;

public interface ITenantRepository : IBaseRepository<Tenant>
{
    Task<Tenant?> GetBySlugAsync(string slug);
    Task<bool> SlugExistsAsync(string slug);
}
