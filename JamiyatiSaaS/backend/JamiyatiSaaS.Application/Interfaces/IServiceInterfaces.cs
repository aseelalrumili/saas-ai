using JamiyatiSaaS.Application.DTOs;

namespace JamiyatiSaaS.Application.Interfaces;

public interface IAssociationService
{
    Task<PagedResult<AssociationDto>> GetAllAsync(int tenantId, int pageNumber = 1, int pageSize = 10);
    Task<AssociationDto?> GetByIdAsync(int id, int tenantId);
    Task<AssociationDto> CreateAsync(CreateAssociationDto dto, int tenantId);
    Task UpdateAsync(int id, UpdateAssociationDto dto, int tenantId);
    Task DeleteAsync(int id, int tenantId);
}

public interface ISupervisorService
{
    Task<PagedResult<SupervisorDto>> GetAllAsync(int tenantId, int associationId, int pageNumber = 1, int pageSize = 10);
    Task<SupervisorDto?> GetByIdAsync(int id, int tenantId);
    Task<SupervisorDto> CreateAsync(CreateSupervisorDto dto, int tenantId);
    Task DeleteAsync(int id, int tenantId);
}

public interface IDriverService
{
    Task<PagedResult<DriverDto>> GetAllAsync(int tenantId, int associationId, int pageNumber = 1, int pageSize = 10);
    Task<DriverDto?> GetByIdAsync(int id, int tenantId);
    Task<DriverDto> CreateAsync(CreateDriverDto dto, int tenantId);
    Task DeleteAsync(int id, int tenantId);
    Task ToggleAvailabilityAsync(int id, int tenantId);
}

public interface IDonorService
{
    Task<PagedResult<DonorDto>> GetAllAsync(int tenantId, int pageNumber = 1, int pageSize = 10);
    Task<DonorDto?> GetByIdAsync(int id, int tenantId);
    Task<DonorDto> CreateAsync(CreateDonorDto dto, int tenantId);
    Task UpdateAsync(int id, CreateDonorDto dto, int tenantId);
    Task DeleteAsync(int id, int tenantId);
}

public interface IDonationService
{
    Task<PagedResult<DonationDto>> GetAllAsync(int tenantId, int? associationId = null, int pageNumber = 1, int pageSize = 10);
    Task<DonationDto?> GetByIdAsync(int id, int tenantId);
    Task<DonationDto> CreateAsync(CreateDonationDto dto, int tenantId, int userId);
    Task UpdateStatusAsync(int id, string status, int tenantId);
    Task AssignDriverAsync(int id, int driverId, int tenantId);
    Task DeleteAsync(int id, int tenantId);
}

public interface INotificationService
{
    Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int tenantId, bool unreadOnly = false, int pageNumber = 1, int pageSize = 20);
    Task<int> GetUnreadCountAsync(int userId, int tenantId);
    Task MarkAsReadAsync(int notificationId, int userId);
    Task MarkAllAsReadAsync(int userId, int tenantId);
    Task SendNotificationAsync(int tenantId, int? userId, string title, string message, string type);
}

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(int tenantId, int? associationId = null);
}

public interface IReportService
{
    Task<PagedResult<ReportDto>> GetReportsAsync(int tenantId, int pageNumber = 1, int pageSize = 10);
    Task<ReportDto> GenerateReportAsync(GenerateReportRequest request, int tenantId, int userId);
    Task<string> ExportReportAsync(int reportId, int tenantId, string format);
}
