using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DonationsController : ControllerBase
{
    private readonly IDonationService _donationService;
    private readonly ITenantProvider _tenantProvider;

    public DonationsController(IDonationService donationService, ITenantProvider tenantProvider)
    {
        _donationService = donationService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<DonationDto>>> GetAll(
        [FromQuery] int? associationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _donationService.GetAllAsync(tenantId, associationId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DonationDto>> GetById(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _donationService.GetByIdAsync(id, tenantId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<DonationDto>> Create([FromBody] CreateDonationDto dto)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var result = await _donationService.CreateAsync(dto, tenantId, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _donationService.UpdateStatusAsync(id, status, tenantId);
        return NoContent();
    }

    [HttpPatch("{id}/assign-driver")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin,Supervisor")]
    public async Task<ActionResult> AssignDriver(int id, [FromBody] int driverId)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _donationService.AssignDriverAsync(id, driverId, tenantId);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult> Delete(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _donationService.DeleteAsync(id, tenantId);
        return NoContent();
    }
}
