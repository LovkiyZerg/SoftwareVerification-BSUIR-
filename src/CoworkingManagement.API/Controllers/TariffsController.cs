using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Tariffs;
using CoworkingManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoworkingManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TariffsController : ControllerBase
{
    private readonly ITariffService _tariffService;

    public TariffsController(ITariffService tariffService) => _tariffService = tariffService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _tariffService.GetAllAsync();
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _tariffService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateTariffRequest request)
    {
        var result = await _tariffService.CreateAsync(request);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTariffRequest request)
    {
        var result = await _tariffService.UpdateAsync(id, request);
        if (!result.IsSuccess)
        {
            return result.Error == AppErrors.Tariff.NotFound
                ? NotFound(new { error = result.Error })
                : BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _tariffService.DeleteAsync(id);
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return NoContent();
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> CalculateCost([FromBody] CalculateCostRequest request)
    {
        var result = await _tariffService.CalculateCostAsync(request);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }
}
