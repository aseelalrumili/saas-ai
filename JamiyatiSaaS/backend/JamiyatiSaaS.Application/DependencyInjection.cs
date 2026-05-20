using Microsoft.Extensions.DependencyInjection;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Application.Services;

namespace JamiyatiSaaS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAssociationService, AssociationService>();
        services.AddScoped<ISupervisorService, SupervisorService>();
        services.AddScoped<IDriverService, DriverService>();
        services.AddScoped<IDonorService, DonorService>();
        services.AddScoped<IDonationService, DonationService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
