using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class AssociationService : IAssociationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AssociationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<AssociationDto>> GetAllAsync(int tenantId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Associations.Query()
            .Where(a => a.TenantId == tenantId && !a.IsDeleted)
            .Include(a => a.Supervisors)
            .Include(a => a.Drivers)
            .Include(a => a.Donations);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<AssociationDto>
        {
            Items = items.Select(a => new AssociationDto
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                Address = a.Address,
                City = a.City,
                PhoneNumber = a.PhoneNumber,
                Email = a.Email,
                IsActive = a.IsActive,
                SupervisorCount = a.Supervisors.Count,
                DriverCount = a.Drivers.Count,
                DonationCount = a.Donations.Count,
                CreatedAt = a.CreatedAt
            }),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<AssociationDto?> GetByIdAsync(int id, int tenantId)
    {
        var association = await _unitOfWork.Associations.Query()
            .Include(a => a.Supervisors)
            .Include(a => a.Drivers)
            .Include(a => a.Donations)
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId && !a.IsDeleted);

        if (association == null) return null;

        return new AssociationDto
        {
            Id = association.Id,
            Name = association.Name,
            Description = association.Description,
            Address = association.Address,
            City = association.City,
            PhoneNumber = association.PhoneNumber,
            Email = association.Email,
            IsActive = association.IsActive,
            SupervisorCount = association.Supervisors.Count,
            DriverCount = association.Drivers.Count,
            DonationCount = association.Donations.Count,
            CreatedAt = association.CreatedAt
        };
    }

    public async Task<AssociationDto> CreateAsync(CreateAssociationDto dto, int tenantId)
    {
        var association = new Association
        {
            TenantId = tenantId,
            Name = dto.Name,
            Description = dto.Description,
            Address = dto.Address,
            City = dto.City,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Associations.AddAsync(association);
        await _unitOfWork.SaveChangesAsync();

        return await GetByIdAsync(association.Id, tenantId) ?? throw new InvalidOperationException("Failed to create association");
    }

    public async Task UpdateAsync(int id, UpdateAssociationDto dto, int tenantId)
    {
        var association = await _unitOfWork.Associations.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId && !a.IsDeleted)
            ?? throw new KeyNotFoundException("Association not found");

        association.Name = dto.Name;
        association.Description = dto.Description;
        association.Address = dto.Address;
        association.City = dto.City;
        association.PhoneNumber = dto.PhoneNumber;
        association.Email = dto.Email;
        association.IsActive = dto.IsActive;
        association.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, int tenantId)
    {
        var association = await _unitOfWork.Associations.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId && !a.IsDeleted)
            ?? throw new KeyNotFoundException("Association not found");

        association.IsDeleted = true;
        association.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }
}
