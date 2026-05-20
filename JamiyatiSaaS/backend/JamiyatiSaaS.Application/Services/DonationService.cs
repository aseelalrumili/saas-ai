using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace JamiyatiSaaS.Application.Services;

public class DonationService : IDonationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DonationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<DonationDto>> GetAllAsync(int tenantId, int? associationId = null, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Donations.Query()
            .Where(d => d.TenantId == tenantId && !d.IsDeleted);

        if (associationId.HasValue)
            query = query.Where(d => d.AssociationId == associationId.Value);

        var total = await query.CountAsync();
        var items = await query
            .Include(d => d.Association)
            .Include(d => d.Donor)
            .Include(d => d.Driver).ThenInclude(dr => dr!.User)
            .Include(d => d.Items)
            .OrderByDescending(d => d.DonationDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<DonationDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<DonationDto?> GetByIdAsync(int id, int tenantId)
    {
        var donation = await _unitOfWork.Donations.Query()
            .Include(d => d.Association)
            .Include(d => d.Donor)
            .Include(d => d.Driver).ThenInclude(dr => dr!.User)
            .Include(d => d.Items)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted);

        return donation == null ? null : MapToDto(donation);
    }

    public async Task<DonationDto> CreateAsync(CreateDonationDto dto, int tenantId, int userId)
    {
        var donation = new Donation
        {
            TenantId = tenantId,
            AssociationId = dto.AssociationId,
            DonorId = dto.DonorId,
            DriverId = dto.DriverId,
            Category = dto.Category == "Cash" ? DonationCategory.Cash : DonationCategory.InKind,
            Status = DonationStatus.Pending,
            Amount = dto.Amount,
            Description = dto.Description,
            Notes = dto.Notes,
            DonationDate = DateTime.UtcNow,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        if (dto.Items.Any())
        {
            donation.Items = dto.Items.Select(i => new DonationItem
            {
                ItemName = i.ItemName,
                Quantity = i.Quantity,
                Unit = i.Unit,
                EstimatedValue = i.EstimatedValue,
                CreatedAt = DateTime.UtcNow
            }).ToList();
        }

        await _unitOfWork.Donations.AddAsync(donation);
        await _unitOfWork.SaveChangesAsync();

        return (await GetByIdAsync(donation.Id, tenantId))!;
    }

    public async Task UpdateStatusAsync(int id, string status, int tenantId)
    {
        var donation = await _unitOfWork.Donations.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Donation not found");

        donation.Status = status switch
        {
            "Collected" => DonationStatus.Collected,
            "Delivered" => DonationStatus.Delivered,
            "Cancelled" => DonationStatus.Cancelled,
            _ => DonationStatus.Pending
        };

        if (donation.Status == DonationStatus.Collected)
            donation.CollectionDate = DateTime.UtcNow;
        if (donation.Status == DonationStatus.Delivered)
            donation.DeliveryDate = DateTime.UtcNow;

        donation.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AssignDriverAsync(int id, int driverId, int tenantId)
    {
        var donation = await _unitOfWork.Donations.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Donation not found");

        var driver = await _unitOfWork.Drivers.Query()
            .FirstOrDefaultAsync(d => d.Id == driverId && d.Association.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Driver not found");

        donation.DriverId = driverId;
        donation.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, int tenantId)
    {
        var donation = await _unitOfWork.Donations.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Donation not found");

        donation.IsDeleted = true;
        donation.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    private static DonationDto MapToDto(Donation d) => new()
    {
        Id = d.Id,
        AssociationId = d.AssociationId,
        AssociationName = d.Association?.Name ?? "",
        DonorId = d.DonorId,
        DonorName = d.Donor?.FullName ?? "",
        DriverId = d.DriverId,
        DriverName = d.Driver?.User?.FullName ?? "",
        Category = d.Category.ToString(),
        Status = d.Status.ToString(),
        Amount = d.Amount,
        Description = d.Description,
        DonationDate = d.DonationDate,
        CollectionDate = d.CollectionDate,
        DeliveryDate = d.DeliveryDate,
        Notes = d.Notes,
        ReceiptNumber = d.ReceiptNumber,
        Items = d.Items.Select(i => new DonationItemDto
        {
            Id = i.Id,
            ItemName = i.ItemName,
            Quantity = i.Quantity,
            Unit = i.Unit,
            EstimatedValue = i.EstimatedValue
        }).ToList()
    };
}
