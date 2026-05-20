namespace JamiyatiSaaS.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBaseRepository<Tenant> Tenants { get; }
    IBaseRepository<ApplicationUser> Users { get; }
    IBaseRepository<Association> Associations { get; }
    IBaseRepository<Supervisor> Supervisors { get; }
    IBaseRepository<Driver> Drivers { get; }
    IBaseRepository<Donor> Donors { get; }
    IBaseRepository<Donation> Donations { get; }
    IBaseRepository<DonationItem> DonationItems { get; }
    IBaseRepository<Notification> Notifications { get; }
    IBaseRepository<AuditLog> AuditLogs { get; }
    IBaseRepository<Report> Reports { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
