using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/associations/{associationId}/[controller]")]
[Authorize]
public class DriversController : ControllerBase
{
    private readonly IDriverService _driverService;
    private readonly ITenantProvider _tenantProvider;

    public DriversController(IDriverService driverService, ITenantProvider tenantProvider)
    {
        _driverService = driverService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<DriverDto>>> GetAll(int associationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _driverService.GetAllAsync(tenantId, associationId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DriverDto>> GetById(int associationId, int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _driverService.GetByIdAsync(id, tenantId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult<DriverDto>> Create(int associationId, [FromBody] CreateDriverDto dto)
    {
        dto.AssociationId = associationId;
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _driverService.CreateAsync(dto, tenantId);
        return CreatedAtAction(nameof(GetById), new { associationId, id = result.Id }, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult> Delete(int associationId, int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _driverService.DeleteAsync(id, tenantId);
        return NoContent();
    }

    [HttpPatch("{id}/toggle-availability")]
    public async Task<ActionResult> ToggleAvailability(int associationId, int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _driverService.ToggleAvailabilityAsync(id, tenantId);
        return NoContent();
    }
}
