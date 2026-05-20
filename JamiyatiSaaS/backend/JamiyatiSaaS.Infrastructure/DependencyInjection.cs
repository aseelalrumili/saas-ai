using Microsoft.Extensions.DependencyInjection;
using JamiyatiSaaS.Domain.Interfaces;
using JamiyatiSaaS.Infrastructure.Data;
using JamiyatiSaaS.Infrastructure.Services;

namespace JamiyatiSaaS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<IAuditService, AuditService>();

        return services;
    }
}
