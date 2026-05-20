using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/associations/{associationId}/[controller]")]
[Authorize]
public class SupervisorsController : ControllerBase
{
    private readonly ISupervisorService _supervisorService;
    private readonly ITenantProvider _tenantProvider;

    public SupervisorsController(ISupervisorService supervisorService, ITenantProvider tenantProvider)
    {
        _supervisorService = supervisorService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<SupervisorDto>>> GetAll(int associationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _supervisorService.GetAllAsync(tenantId, associationId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SupervisorDto>> GetById(int associationId, int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _supervisorService.GetByIdAsync(id, tenantId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult<SupervisorDto>> Create(int associationId, [FromBody] CreateSupervisorDto dto)
    {
        dto.AssociationId = associationId;
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _supervisorService.CreateAsync(dto, tenantId);
        return CreatedAtAction(nameof(GetById), new { associationId, id = result.Id }, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult> Delete(int associationId, int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _supervisorService.DeleteAsync(id, tenantId);
        return NoContent();
    }
}
