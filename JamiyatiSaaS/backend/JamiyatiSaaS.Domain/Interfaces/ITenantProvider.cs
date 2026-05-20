using JamiyatiSaaS.Domain.Entities;

namespace JamiyatiSaaS.Domain.Interfaces;

public interface ITenantProvider
{
    int GetCurrentTenantId();
    string GetCurrentTenantSlug();
    Task<Tenant?> GetCurrentTenantAsync();
}
