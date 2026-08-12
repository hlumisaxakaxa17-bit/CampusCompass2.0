using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Building;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuildingsController : ControllerBase
{
    private readonly IBuildingService _service;

    public BuildingsController(IBuildingService service)
    {
        _service = service;
    }

    // GET: api/Buildings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BuildingDto>>> GetAll()
    {
        var buildings = await _service.GetAllAsync();
        return Ok(buildings);
    }

    // GET: api/Buildings/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BuildingDto>> GetById(int id)
    {
        var building = await _service.GetByIdAsync(id);

        if (building == null)
            return NotFound();

        return Ok(building);
    }

    // GET: api/Buildings/campus/1
    [HttpGet("campus/{campusId}")]
    public async Task<ActionResult<IEnumerable<BuildingDto>>> GetByCampus(int campusId)
    {
        var buildings = await _service.GetByCampusAsync(campusId);
        return Ok(buildings);
    }

    // POST: api/Buildings
    [HttpPost]
    public async Task<ActionResult<BuildingDto>> Create(CreateBuildingDto dto)
    {
        var building = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = building.Id },
            building);
    }

    // PUT: api/Buildings/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBuildingDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Buildings/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
