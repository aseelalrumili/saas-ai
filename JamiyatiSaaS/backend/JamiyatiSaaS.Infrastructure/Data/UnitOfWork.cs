using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Interfaces;

namespace JamiyatiSaaS.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IBaseRepository<Tenant>? _tenants;
    private IBaseRepository<ApplicationUser>? _users;
    private IBaseRepository<Association>? _associations;
    private IBaseRepository<Supervisor>? _supervisors;
    private IBaseRepository<Driver>? _drivers;
    private IBaseRepository<Donor>? _donors;
    private IBaseRepository<Donation>? _donations;
    private IBaseRepository<DonationItem>? _donationItems;
    private IBaseRepository<Notification>? _notifications;
    private IBaseRepository<AuditLog>? _auditLogs;
    private IBaseRepository<Report>? _reports;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IBaseRepository<Tenant> Tenants => _tenants ??= new BaseRepository<Tenant>(_context);
    public IBaseRepository<ApplicationUser> Users => _users ??= new BaseRepository<ApplicationUser>(_context);
    public IBaseRepository<Association> Associations => _associations ??= new BaseRepository<Association>(_context);
    public IBaseRepository<Supervisor> Supervisors => _supervisors ??= new BaseRepository<Supervisor>(_context);
    public IBaseRepository<Driver> Drivers => _drivers ??= new BaseRepository<Driver>(_context);
    public IBaseRepository<Donor> Donors => _donors ??= new BaseRepository<Donor>(_context);
    public IBaseRepository<Donation> Donations => _donations ??= new BaseRepository<Donation>(_context);
    public IBaseRepository<DonationItem> DonationItems => _donationItems ??= new BaseRepository<DonationItem>(_context);
    public IBaseRepository<Notification> Notifications => _notifications ??= new BaseRepository<Notification>(_context);
    public IBaseRepository<AuditLog> AuditLogs => _auditLogs ??= new BaseRepository<AuditLog>(_context);
    public IBaseRepository<Report> Reports => _reports ??= new BaseRepository<Report>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
