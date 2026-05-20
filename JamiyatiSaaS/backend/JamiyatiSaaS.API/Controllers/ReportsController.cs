using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ITenantProvider _tenantProvider;

    public ReportsController(IReportService reportService, ITenantProvider tenantProvider)
    {
        _reportService = reportService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReportDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _reportService.GetReportsAsync(tenantId, page, pageSize);
        return Ok(result);
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ReportDto>> Generate([FromBody] GenerateReportRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _reportService.GenerateReportAsync(request, tenantId, userId);
        return Ok(result);
    }

    [HttpGet("{id}/export")]
    public async Task<ActionResult<string>> Export(int id, [FromQuery] string format = "json")
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _reportService.ExportReportAsync(id, tenantId, format);
        return Ok(result);
    }
}
