using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Floor;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloorsController : ControllerBase
{
    private readonly IFloorService _service;

    public FloorsController(IFloorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FloorDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FloorDto>> GetById(int id)
    {
        var floor = await _service.GetByIdAsync(id);

        if (floor == null)
            return NotFound();

        return Ok(floor);
    }

    [HttpGet("building/{buildingId}")]
    public async Task<ActionResult<IEnumerable<FloorDto>>> GetByBuilding(int buildingId)
    {
        return Ok(await _service.GetByBuildingAsync(buildingId));
    }

    [HttpPost]
    public async Task<ActionResult<FloorDto>> Create(CreateFloorDto dto)
    {
        var floor = await _service.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = floor.Id }, floor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateFloorDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
