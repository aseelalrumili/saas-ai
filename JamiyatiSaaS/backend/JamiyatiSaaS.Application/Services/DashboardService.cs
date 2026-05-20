using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(int tenantId, int? associationId = null)
    {
        var donationsQuery = _unitOfWork.Donations.Query()
            .Where(d => d.TenantId == tenantId && !d.IsDeleted);

        if (associationId.HasValue)
            donationsQuery = donationsQuery.Where(d => d.AssociationId == associationId.Value);

        var totalDonations = await donationsQuery.CountAsync();
        var cashDonations = await donationsQuery
            .Where(d => d.Category == Domain.Enums.DonationCategory.Cash && d.Amount.HasValue)
            .SumAsync(d => d.Amount ?? 0);
        var pendingDonations = await donationsQuery.CountAsync(d => d.Status == Domain.Enums.DonationStatus.Pending);
        var deliveredDonations = await donationsQuery.CountAsync(d => d.Status == Domain.Enums.DonationStatus.Delivered);

        var monthlyData = await donationsQuery
            .Where(d => d.DonationDate.Year >= DateTime.UtcNow.Year - 1)
            .GroupBy(d => new { d.DonationDate.Year, d.DonationDate.Month })
            .Select(g => new MonthlyDonationDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                CashAmount = g.Where(d => d.Category == Domain.Enums.DonationCategory.Cash).Sum(d => d.Amount ?? 0),
                InKindCount = g.Count(d => d.Category == Domain.Enums.DonationCategory.InKind)
            })
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToListAsync();

        var topAssociations = await _unitOfWork.Associations.Query()
            .Where(a => a.TenantId == tenantId && !a.IsDeleted)
            .Select(a => new AssociationStatsDto
            {
                AssociationId = a.Id,
                AssociationName = a.Name,
                DonationCount = a.Donations.Count(d => !d.IsDeleted),
                TotalCashAmount = a.Donations
                    .Where(d => !d.IsDeleted && d.Category == Domain.Enums.DonationCategory.Cash)
                    .Sum(d => d.Amount ?? 0)
            })
            .OrderByDescending(a => a.TotalCashAmount)
            .Take(5)
            .ToListAsync();

        return new DashboardStatsDto
        {
            TotalAssociations = await _unitOfWork.Associations.CountAsync(a => a.TenantId == tenantId && !a.IsDeleted),
            ActiveSupervisors = await _unitOfWork.Users.CountAsync(u => u.TenantId == tenantId && u.Role == Domain.Enums.UserRole.Supervisor && u.IsActive),
            ActiveDrivers = await _unitOfWork.Users.CountAsync(u => u.TenantId == tenantId && u.Role == Domain.Enums.UserRole.Driver && u.IsActive),
            TotalDonors = await _unitOfWork.Donors.CountAsync(d => d.TenantId == tenantId && !d.IsDeleted),
            TotalDonations = totalDonations,
            TotalCashDonations = cashDonations,
            PendingDonations = pendingDonations,
            DeliveredDonations = deliveredDonations,
            MonthlyDonations = monthlyData,
            TopAssociations = topAssociations
        };
    }
}
