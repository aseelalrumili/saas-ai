using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ITenantProvider _tenantProvider;

    public DashboardController(IDashboardService dashboardService, ITenantProvider tenantProvider)
    {
        _dashboardService = dashboardService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats([FromQuery] int? associationId = null)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _dashboardService.GetStatsAsync(tenantId, associationId);
        return Ok(result);
    }
}
