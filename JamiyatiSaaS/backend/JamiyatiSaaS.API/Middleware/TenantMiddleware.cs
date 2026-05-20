using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.API.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
    {
        var slug = context.Request.Headers["X-Tenant-Slug"].FirstOrDefault();

        if (!string.IsNullOrEmpty(slug))
        {
            var tenant = await dbContext.Tenants
                .Where(t => t.Slug == slug && t.IsActive)
                .FirstOrDefaultAsync();

            if (tenant != null)
            {
                dbContext.CurrentTenantId = tenant.Id;
                context.Items["Tenant"] = tenant;
                context.Items["TenantId"] = tenant.Id;
            }
        }
        else
        {
            // Try to get tenant from JWT claim
            var tenantClaim = context.User?.FindFirst("tenant_id")?.Value;
            if (tenantClaim != null)
            {
                dbContext.CurrentTenantId = int.Parse(tenantClaim);
            }
        }

        await _next(context);
    }
}
