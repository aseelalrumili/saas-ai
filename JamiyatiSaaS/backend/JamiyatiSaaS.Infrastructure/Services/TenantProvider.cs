using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Interfaces;

namespace JamiyatiSaaS.Infrastructure.Services;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int GetCurrentTenantId()
    {
        var claim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id")?.Value;
        return claim != null ? int.Parse(claim) : 0;
    }

    public string GetCurrentTenantSlug()
    {
        var slug = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Slug"].FirstOrDefault();
        return slug ?? string.Empty;
    }

    public async Task<Tenant?> GetCurrentTenantAsync()
    {
        var slug = GetCurrentTenantSlug();
        if (string.IsNullOrEmpty(slug)) return null;

        // This would need a service to look up - simplified here
        return await Task.FromResult(new Tenant { Slug = slug });
    }
}
