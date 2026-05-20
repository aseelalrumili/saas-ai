using JamiyatiSaaS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public int CurrentTenantId { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Association> Associations => Set<Association>();
    public DbSet<Supervisor> Supervisors => Set<Supervisor>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Donor> Donors => Set<Donor>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationItem> DonationItems => Set<DonationItem>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global query filter for multi-tenancy
        modelBuilder.Entity<ApplicationUser>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Association>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Donation>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Donor>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Notification>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<AuditLog>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Report>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Supervisor>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Driver>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<DonationItem>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Tenant>().HasQueryFilter(e => !e.IsDeleted);

        // Tenant
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenants");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Slug).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.ContactEmail).HasMaxLength(256);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.ConnectionString).HasMaxLength(500);
            entity.Property(e => e.LicenseKey).HasMaxLength(200);
        });

        // User
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.RefreshToken).HasMaxLength(500);
            entity.HasIndex(e => new { e.TenantId, e.Email }).IsUnique();
            entity.HasOne(e => e.Tenant).WithMany(t => t.Users).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
        });

        // Association
        modelBuilder.Entity<Association>(entity =>
        {
            entity.ToTable("Associations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.HasOne(e => e.Tenant).WithMany(t => t.Associations).HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
        });

        // Supervisor
        modelBuilder.Entity<Supervisor>(entity =>
        {
            entity.ToTable("Supervisors");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.HasOne(e => e.User).WithOne(u => u.Supervisor).HasForeignKey<Supervisor>(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Association).WithMany(a => a.Supervisors).HasForeignKey(e => e.AssociationId).OnDelete(DeleteBehavior.Restrict);
        });

        // Driver
        modelBuilder.Entity<Driver>(entity =>
        {
            entity.ToTable("Drivers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
            entity.Property(e => e.VehiclePlate).HasMaxLength(20);
            entity.Property(e => e.VehicleModel).HasMaxLength(100);
            entity.HasOne(e => e.User).WithOne(u => u.Driver).HasForeignKey<Driver>(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Association).WithMany(a => a.Drivers).HasForeignKey(e => e.AssociationId).OnDelete(DeleteBehavior.Restrict);
        });

        // Donor
        modelBuilder.Entity<Donor>(entity =>
        {
            entity.ToTable("Donors");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.HasOne(e => e.Tenant).WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.AssociatedUser).WithMany().HasForeignKey(e => e.AssociatedUserId).OnDelete(DeleteBehavior.SetNull);
        });

        // Donation
        modelBuilder.Entity<Donation>(entity =>
        {
            entity.ToTable("Donations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(50);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.Tenant).WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Association).WithMany(a => a.Donations).HasForeignKey(e => e.AssociationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Donor).WithMany(d => d.Donations).HasForeignKey(e => e.DonorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Driver).WithMany(d => d.Donations).HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CreatedByUser).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        // DonationItem
        modelBuilder.Entity<DonationItem>(entity =>
        {
            entity.ToTable("DonationItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.EstimatedValue).HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.Donation).WithMany(d => d.Items).HasForeignKey(e => e.DonationId).OnDelete(DeleteBehavior.Cascade);
        });

        // Notification
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Message).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.ReferenceType).HasMaxLength(100);
            entity.HasOne(e => e.Tenant).WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.SetNull);
        });

        // AuditLog
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.HasOne(e => e.Tenant).WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.SetNull);
        });

        // Report
        modelBuilder.Entity<Report>(entity =>
        {
            entity.ToTable("Reports");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ReportType).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Tenant).WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Association).WithMany().HasForeignKey(e => e.AssociationId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.GeneratedByUser).WithMany().HasForeignKey(e => e.GeneratedByUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
