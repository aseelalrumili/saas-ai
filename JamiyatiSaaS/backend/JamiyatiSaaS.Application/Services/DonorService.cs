using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class DonorService : IDonorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DonorService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<DonorDto>> GetAllAsync(int tenantId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Donors.Query()
            .Where(d => d.TenantId == tenantId && !d.IsDeleted)
            .Include(d => d.Donations);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<DonorDto>
        {
            Items = items.Select(d => new DonorDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber,
                Address = d.Address,
                IsAnonymous = d.IsAnonymous,
                DonationCount = d.Donations.Count,
                TotalDonations = d.Donations.Where(dn => dn.Amount.HasValue).Sum(dn => dn.Amount),
                CreatedAt = d.CreatedAt
            }),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<DonorDto?> GetByIdAsync(int id, int tenantId)
    {
        var donor = await _unitOfWork.Donors.Query()
            .Include(d => d.Donations)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted);

        if (donor == null) return null;

        return new DonorDto
        {
            Id = donor.Id,
            FullName = donor.FullName,
            Email = donor.Email,
            PhoneNumber = donor.PhoneNumber,
            Address = donor.Address,
            IsAnonymous = donor.IsAnonymous,
            DonationCount = donor.Donations.Count,
            TotalDonations = donor.Donations.Where(d => d.Amount.HasValue).Sum(d => d.Amount),
            CreatedAt = donor.CreatedAt
        };
    }

    public async Task<DonorDto> CreateAsync(CreateDonorDto dto, int tenantId)
    {
        var donor = new Donor
        {
            TenantId = tenantId,
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            IsAnonymous = dto.IsAnonymous,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Donors.AddAsync(donor);
        await _unitOfWork.SaveChangesAsync();

        return (await GetByIdAsync(donor.Id, tenantId))!;
    }

    public async Task UpdateAsync(int id, CreateDonorDto dto, int tenantId)
    {
        var donor = await _unitOfWork.Donors.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Donor not found");

        donor.FullName = dto.FullName;
        donor.Email = dto.Email;
        donor.PhoneNumber = dto.PhoneNumber;
        donor.Address = dto.Address;
        donor.IsAnonymous = dto.IsAnonymous;
        donor.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, int tenantId)
    {
        var donor = await _unitOfWork.Donors.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId && !d.IsDeleted)
            ?? throw new KeyNotFoundException("Donor not found");

        donor.IsDeleted = true;
        donor.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }
}
