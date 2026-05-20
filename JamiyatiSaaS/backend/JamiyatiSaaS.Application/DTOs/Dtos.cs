using JamiyatiSaaS.Domain.Enums;

namespace JamiyatiSaaS.Application.DTOs;

public class AssociationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public int SupervisorCount { get; set; }
    public int DriverCount { get; set; }
    public int DonationCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAssociationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
}

public class UpdateAssociationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}

public class SupervisorDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AssociationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Position { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; }
}

public class CreateSupervisorDto
{
    public int AssociationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Position { get; set; }
    public bool IsPrimary { get; set; }
}

public class DriverDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AssociationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleModel { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsActive { get; set; }
}

public class CreateDriverDto
{
    public int AssociationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleModel { get; set; }
}

public class DonorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsAnonymous { get; set; }
    public int DonationCount { get; set; }
    public decimal? TotalDonations { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateDonorDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsAnonymous { get; set; }
}

public class DonationDto
{
    public int Id { get; set; }
    public int AssociationId { get; set; }
    public string AssociationName { get; set; } = string.Empty;
    public int DonorId { get; set; }
    public string DonorName { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string? DriverName { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Description { get; set; }
    public DateTime DonationDate { get; set; }
    public DateTime? CollectionDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? Notes { get; set; }
    public string? ReceiptNumber { get; set; }
    public List<DonationItemDto> Items { get; set; } = new();
}

public class DonationItemDto
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? EstimatedValue { get; set; }
}

public class CreateDonationDto
{
    public int AssociationId { get; set; }
    public int DonorId { get; set; }
    public int? DriverId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public List<CreateDonationItemDto> Items { get; set; } = new();
}

public class CreateDonationItemDto
{
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? EstimatedValue { get; set; }
}

public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DashboardStatsDto
{
    public int TotalAssociations { get; set; }
    public int ActiveSupervisors { get; set; }
    public int ActiveDrivers { get; set; }
    public int TotalDonors { get; set; }
    public int TotalDonations { get; set; }
    public decimal TotalCashDonations { get; set; }
    public int PendingDonations { get; set; }
    public int DeliveredDonations { get; set; }
    public List<MonthlyDonationDto> MonthlyDonations { get; set; } = new();
    public List<AssociationStatsDto> TopAssociations { get; set; } = new();
}

public class MonthlyDonationDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal CashAmount { get; set; }
    public int InKindCount { get; set; }
}

public class AssociationStatsDto
{
    public int AssociationId { get; set; }
    public string AssociationName { get; set; } = string.Empty;
    public int DonationCount { get; set; }
    public decimal TotalCashAmount { get; set; }
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class ReportDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string GeneratedByUserName { get; set; } = string.Empty;
}

public class GenerateReportRequest
{
    public string ReportType { get; set; } = string.Empty;
    public int? AssociationId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
