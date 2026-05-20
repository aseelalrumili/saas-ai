using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssociationsController : ControllerBase
{
    private readonly IAssociationService _associationService;
    private readonly ITenantProvider _tenantProvider;

    public AssociationsController(IAssociationService associationService, ITenantProvider tenantProvider)
    {
        _associationService = associationService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AssociationDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _associationService.GetAllAsync(tenantId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AssociationDto>> GetById(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _associationService.GetByIdAsync(id, tenantId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult<AssociationDto>> Create([FromBody] CreateAssociationDto dto)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _associationService.CreateAsync(dto, tenantId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateAssociationDto dto)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _associationService.UpdateAsync(id, dto, tenantId);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult> Delete(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _associationService.DeleteAsync(id, tenantId);
        return NoContent();
    }
}
