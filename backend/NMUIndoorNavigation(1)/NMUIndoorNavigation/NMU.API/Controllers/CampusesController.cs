using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Campus;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CampusesController : ControllerBase
{
    private readonly ICampusService _service;

    public CampusesController(ICampusService service)
    {
        _service = service;
    }

    // GET: api/Campuses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CampusDto>>> GetAll()
    {
        var campuses = await _service.GetAllAsync();
        return Ok(campuses);
    }

    // GET: api/Campuses/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CampusDto>> GetById(int id)
    {
        var campus = await _service.GetByIdAsync(id);

        if (campus == null)
            return NotFound();

        return Ok(campus);
    }

    // POST: api/Campuses
    [HttpPost]
    public async Task<ActionResult<CampusDto>> Create(CreateCampusDto dto)
    {
        var createdCampus = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdCampus.Id },
            createdCampus);
    }

    // PUT: api/Campuses/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCampusDto dto)
    {
        if (id != dto.Id)
            return BadRequest("The route ID does not match the DTO ID.");

        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Campuses/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
