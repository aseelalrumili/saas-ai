using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IMapper _mapper;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _mapper = mapper;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        Tenant? tenant = null;
        if (!string.IsNullOrEmpty(request.TenantSlug))
        {
            var tenants = await _unitOfWork.Tenants.FindAsync(t => t.Slug == request.TenantSlug && t.IsActive);
            tenant = tenants.FirstOrDefault();
            if (tenant == null)
                throw new UnauthorizedAccessException("Tenant not found or inactive");
        }

        var usersQuery = _unitOfWork.Users.Query()
            .Include(u => u.Tenant)
            .Include(u => u.Supervisor)
            .Include(u => u.Driver);

        var users = tenant != null
            ? await usersQuery.Where(u => u.Email == request.Email && u.TenantId == tenant.Id).ToListAsync()
            : await usersQuery.Where(u => u.Email == request.Email).ToListAsync();

        var user = users.FirstOrDefault(u => PasswordService.VerifyPassword(request.Password, u.PasswordHash));

        if (user == null)
            throw new UnauthorizedAccessException("Invalid credentials");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated");

        return await GenerateLoginResponse(user);
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        var existingSlug = await _unitOfWork.Tenants.FindAsync(t => t.Slug == request.TenantSlug);
        if (existingSlug.Any())
            throw new InvalidOperationException("Tenant slug already exists");

        var existingEmail = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
        if (existingEmail.Any())
            throw new InvalidOperationException("Email already registered");

        var tenant = new Tenant
        {
            Name = request.TenantName,
            Slug = request.TenantSlug,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Tenants.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync();

        var user = new ApplicationUser
        {
            TenantId = tenant.Id,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = PasswordService.HashPassword(request.Password),
            PhoneNumber = request.PhoneNumber,
            Role = UserRole.SuperAdmin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return await GenerateLoginResponse(user);
    }

    public async Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var userId = _jwtService.ValidateToken(request.AccessToken);
        if (userId == null)
            throw new UnauthorizedAccessException("Invalid access token");

        var users = await _unitOfWork.Users.FindAsync(u => u.Id == userId && u.RefreshToken == request.RefreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
        var user = users.FirstOrDefault();
        if (user == null)
            throw new UnauthorizedAccessException("Invalid or expired refresh token");

        return await GenerateLoginResponse(user);
    }

    public async Task LogoutAsync(int userId)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Id == userId);
        var user = users.FirstOrDefault();
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Id == userId);
        var user = users.FirstOrDefault()
            ?? throw new KeyNotFoundException("User not found");

        if (!PasswordService.VerifyPassword(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect");

        user.PasswordHash = PasswordService.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<LoginResponse> GenerateLoginResponse(ApplicationUser user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _unitOfWork.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(8),
            User = new UserDto
            {
                Id = user.Id,
                TenantId = user.TenantId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.ToString(),
                TenantName = user.Tenant?.Name,
                TenantSlug = user.Tenant?.Slug,
                AssociationId = user.Supervisor?.AssociationId ?? user.Driver?.AssociationId,
                AssociationName = user.Supervisor?.Association?.Name ?? user.Driver?.Association?.Name
            }
        };
    }
}
