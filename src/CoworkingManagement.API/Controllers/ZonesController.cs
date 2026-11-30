using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Zones;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ZonesController : ControllerBase
{
    private readonly IZoneService _zoneService;

    public ZonesController(IZoneService zoneService) => _zoneService = zoneService;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? locationId,
        [FromQuery] ZoneType? type,
        [FromQuery] bool? isAvailable)
    {
        var result = await _zoneService.GetAllAsync(new ZoneFilterRequest(locationId, type, isAvailable));
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _zoneService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateZoneRequest request)
    {
        var result = await _zoneService.CreateAsync(request);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateZoneRequest request)
    {
        var result = await _zoneService.UpdateAsync(id, request);
        if (!result.IsSuccess)
        {
            return result.Error == AppErrors.Zone.NotFound
                ? NotFound(new { error = result.Error })
                : BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _zoneService.DeleteAsync(id);
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return NoContent();
    }
}
