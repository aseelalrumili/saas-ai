using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DonorsController : ControllerBase
{
    private readonly IDonorService _donorService;
    private readonly ITenantProvider _tenantProvider;

    public DonorsController(IDonorService donorService, ITenantProvider tenantProvider)
    {
        _donorService = donorService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<DonorDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _donorService.GetAllAsync(tenantId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DonorDto>> GetById(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _donorService.GetByIdAsync(id, tenantId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<DonorDto>> Create([FromBody] CreateDonorDto dto)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _donorService.CreateAsync(dto, tenantId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] CreateDonorDto dto)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _donorService.UpdateAsync(id, dto, tenantId);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,AssociationAdmin")]
    public async Task<ActionResult> Delete(int id)
    {
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _donorService.DeleteAsync(id, tenantId);
        return NoContent();
    }
}
