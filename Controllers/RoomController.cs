using Microsoft.AspNetCore.Mvc;
using RoomPilot.Contract.Services;
using RoomPilot.Models;

namespace RoomPilot.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rooms = await _roomService.GetAllAsync();
        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Room room)
    {
        var created = await _roomService.CreateAsync(room);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Room updatedRoom)
    {
        var room = await _roomService.UpdateAsync(id, updatedRoom);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _roomService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}
