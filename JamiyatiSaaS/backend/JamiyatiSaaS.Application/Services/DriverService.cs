using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class DriverService : IDriverService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DriverService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<DriverDto>> GetAllAsync(int tenantId, int associationId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Drivers.Query()
            .Where(d => d.Association.TenantId == tenantId && d.AssociationId == associationId && !d.IsDeleted)
            .Include(d => d.User)
            .Include(d => d.Association);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<DriverDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<DriverDto?> GetByIdAsync(int id, int tenantId)
    {
        var driver = await _unitOfWork.Drivers.Query()
            .Include(d => d.User)
            .Include(d => d.Association)
            .FirstOrDefaultAsync(d => d.Id == id && d.Association.TenantId == tenantId && !d.IsDeleted);

        return driver == null ? null : MapToDto(driver);
    }

    public async Task<DriverDto> CreateAsync(CreateDriverDto dto, int tenantId)
    {
        var association = await _unitOfWork.Associations.GetByIdAsync(dto.AssociationId);
        if (association == null || association.TenantId != tenantId)
            throw new KeyNotFoundException("Association not found");

        var user = new ApplicationUser
        {
            TenantId = tenantId,
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = PasswordService.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = UserRole.Driver,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var driver = new Driver
        {
            UserId = user.Id,
            AssociationId = dto.AssociationId,
            LicenseNumber = dto.LicenseNumber,
            VehiclePlate = dto.VehiclePlate,
            VehicleModel = dto.VehicleModel,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Drivers.AddAsync(driver);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(driver);
    }

    public async Task DeleteAsync(int id, int tenantId)
    {
        var driver = await _unitOfWork.Drivers.Query()
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id && d.Association.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Driver not found");

        driver.IsDeleted = true;
        driver.User.IsActive = false;
        driver.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ToggleAvailabilityAsync(int id, int tenantId)
    {
        var driver = await _unitOfWork.Drivers.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.Association.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Driver not found");

        driver.IsAvailable = !driver.IsAvailable;
        driver.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    private static DriverDto MapToDto(Driver d) => new()
    {
        Id = d.Id,
        UserId = d.UserId,
        AssociationId = d.AssociationId,
        FullName = d.User.FullName,
        Email = d.User.Email,
        PhoneNumber = d.User.PhoneNumber,
        LicenseNumber = d.LicenseNumber,
        VehiclePlate = d.VehiclePlate,
        VehicleModel = d.VehicleModel,
        IsAvailable = d.IsAvailable,
        IsActive = d.User.IsActive
    };
}
