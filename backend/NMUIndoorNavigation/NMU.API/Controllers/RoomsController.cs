using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NMU.Core.DTOs.Room;
using NMU.Core.Interfaces.Services;

namespace NMU.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _service;

    public RoomsController(IRoomService service)
    {
        _service = service;
    }

    // GET: api/Rooms
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetAll()
    {
        var rooms = await _service.GetAllAsync();
        return Ok(rooms);
    }

    // GET: api/Rooms/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetById(int id)
    {
        var room = await _service.GetByIdAsync(id);

        if (room == null)
            return NotFound();

        return Ok(room);
    }

    // GET: api/Rooms/floor/1
    [HttpGet("floor/{floorId}")]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetByFloor(int floorId)
    {
        var rooms = await _service.GetByFloorAsync(floorId);
        return Ok(rooms);
    }

    // POST: api/Rooms
    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(CreateRoomDto dto)
    {
        var room = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            room);
    }

    // PUT: api/Rooms/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateRoomDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Rooms/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
