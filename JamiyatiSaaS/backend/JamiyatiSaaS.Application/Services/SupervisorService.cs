using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class SupervisorService : ISupervisorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SupervisorService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<SupervisorDto>> GetAllAsync(int tenantId, int associationId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Supervisors.Query()
            .Where(s => s.Association.TenantId == tenantId && s.AssociationId == associationId && !s.IsDeleted)
            .Include(s => s.User)
            .Include(s => s.Association);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<SupervisorDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<SupervisorDto?> GetByIdAsync(int id, int tenantId)
    {
        var supervisor = await _unitOfWork.Supervisors.Query()
            .Include(s => s.User)
            .Include(s => s.Association)
            .FirstOrDefaultAsync(s => s.Id == id && s.Association.TenantId == tenantId && !s.IsDeleted);

        return supervisor == null ? null : MapToDto(supervisor);
    }

    public async Task<SupervisorDto> CreateAsync(CreateSupervisorDto dto, int tenantId)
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
            Role = UserRole.Supervisor,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var supervisor = new Supervisor
        {
            UserId = user.Id,
            AssociationId = dto.AssociationId,
            Position = dto.Position,
            IsPrimary = dto.IsPrimary,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Supervisors.AddAsync(supervisor);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(supervisor);
    }

    public async Task DeleteAsync(int id, int tenantId)
    {
        var supervisor = await _unitOfWork.Supervisors.Query()
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id && s.Association.TenantId == tenantId && !s.IsDeleted)
            ?? throw new KeyNotFoundException("Supervisor not found");

        supervisor.IsDeleted = true;
        supervisor.User.IsActive = false;
        supervisor.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    private static SupervisorDto MapToDto(Supervisor s) => new()
    {
        Id = s.Id,
        UserId = s.UserId,
        AssociationId = s.AssociationId,
        FullName = s.User.FullName,
        Email = s.User.Email,
        PhoneNumber = s.User.PhoneNumber,
        Position = s.Position,
        IsPrimary = s.IsPrimary,
        IsActive = s.User.IsActive
    };
}
