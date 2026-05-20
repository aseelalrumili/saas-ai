using System.Text.Json;
using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ReportDto>> GetReportsAsync(int tenantId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _unitOfWork.Reports.Query()
            .Where(r => r.TenantId == tenantId && !r.IsDeleted)
            .Include(r => r.GeneratedByUser);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(r => r.GeneratedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<ReportDto>
        {
            Items = items.Select(r => new ReportDto
            {
                Id = r.Id,
                Title = r.Title,
                ReportType = r.ReportType,
                GeneratedAt = r.GeneratedAt,
                GeneratedByUserName = r.GeneratedByUser.FullName
            }),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<ReportDto> GenerateReportAsync(GenerateReportRequest request, int tenantId, int userId)
    {
        var parameters = JsonSerializer.Serialize(new
        {
            request.StartDate,
            request.EndDate,
            request.AssociationId
        });

        var reportData = request.ReportType switch
        {
            "DonationsSummary" => await GenerateDonationsSummary(tenantId, request),
            "AssociationPerformance" => await GenerateAssociationPerformance(tenantId, request),
            "DonorActivity" => await GenerateDonorActivity(tenantId, request),
            _ => throw new ArgumentException($"Unknown report type: {request.ReportType}")
        };

        var report = new Report
        {
            TenantId = tenantId,
            AssociationId = request.AssociationId,
            Title = $"{request.ReportType} - {DateTime.UtcNow:yyyy-MM-dd}",
            ReportType = request.ReportType,
            Parameters = parameters,
            ResultData = JsonSerializer.Serialize(reportData),
            GeneratedAt = DateTime.UtcNow,
            GeneratedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Reports.AddAsync(report);
        await _unitOfWork.SaveChangesAsync();

        return new ReportDto
        {
            Id = report.Id,
            Title = report.Title,
            ReportType = report.ReportType,
            GeneratedAt = report.GeneratedAt,
            GeneratedByUserName = ""
        };
    }

    public async Task<string> ExportReportAsync(int reportId, int tenantId, string format)
    {
        var report = await _unitOfWork.Reports.Query()
            .FirstOrDefaultAsync(r => r.Id == reportId && r.TenantId == tenantId && !r.IsDeleted)
            ?? throw new KeyNotFoundException("Report not found");

        return report.ResultData ?? "{}";
    }

    private async Task<object> GenerateDonationsSummary(int tenantId, GenerateReportRequest request)
    {
        var query = _unitOfWork.Donations.Query()
            .Where(d => d.TenantId == tenantId && !d.IsDeleted);

        if (request.StartDate.HasValue) query = query.Where(d => d.DonationDate >= request.StartDate.Value);
        if (request.EndDate.HasValue) query = query.Where(d => d.DonationDate <= request.EndDate.Value);
        if (request.AssociationId.HasValue) query = query.Where(d => d.AssociationId == request.AssociationId.Value);

        var data = await query
            .GroupBy(d => d.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count(), Total = g.Sum(d => d.Amount ?? 0) })
            .ToListAsync();

        return new { ReportType = "DonationsSummary", Data = data };
    }

    private async Task<object> GenerateAssociationPerformance(int tenantId, GenerateReportRequest request)
    {
        var query = _unitOfWork.Associations.Query()
            .Where(a => a.TenantId == tenantId && !a.IsDeleted)
            .Include(a => a.Donations.Where(d => !d.IsDeleted));

        if (request.StartDate.HasValue)
            query = query.Where(a => a.Donations.Any(d => d.DonationDate >= request.StartDate.Value));

        var data = await query.Select(a => new
        {
            Association = a.Name,
            DonationCount = a.Donations.Count,
            TotalCash = a.Donations.Where(d => d.Category == Domain.Enums.DonationCategory.Cash).Sum(d => d.Amount ?? 0),
            SupervisorCount = a.Supervisors.Count,
            DriverCount = a.Drivers.Count
        }).ToListAsync();

        return new { ReportType = "AssociationPerformance", Data = data };
    }

    private async Task<object> GenerateDonorActivity(int tenantId, GenerateReportRequest request)
    {
        var query = _unitOfWork.Donors.Query()
            .Where(d => d.TenantId == tenantId && !d.IsDeleted)
            .Include(d => d.Donations.Where(dn => !dn.IsDeleted));

        if (request.StartDate.HasValue)
            query = query.Where(d => d.Donations.Any(dn => dn.DonationDate >= request.StartDate.Value));

        var data = await query.Select(d => new
        {
            Donor = d.FullName,
            DonationCount = d.Donations.Count,
            TotalAmount = d.Donations.Where(dn => dn.Amount.HasValue).Sum(dn => dn.Amount),
            LastDonation = d.Donations.OrderByDescending(dn => dn.DonationDate).Select(dn => dn.DonationDate).FirstOrDefault()
        }).OrderByDescending(d => d.TotalAmount).Take(50).ToListAsync();

        return new { ReportType = "DonorActivity", Data = data };
    }
}
