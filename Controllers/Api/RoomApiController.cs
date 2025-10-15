using Microsoft.AspNetCore.Mvc;
using RoomPilot.Contract.Services;
using RoomPilot.Models;

namespace RoomPilot.Controllers.Api;

[ApiController]
[Route("api/rooms")]
public class RoomApiController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomApiController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        IEnumerable<Room> rooms = await _roomService.GetAllAsync();
        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        Room? room = await _roomService.GetByIdAsync(id);
        return OkOrNotFound(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Room room)
    {
        if (room is null)
            return BadRequest(new { message = "Room payload cannot be null." });

        try
        {
            Room? created = await _roomService.CreateAsync(room);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Room updated)
    {
        if (updated is null)
            return BadRequest(new { message = "Room payload cannot be null." });

        try
        {
            Room? saved = await _roomService.UpdateAsync(id, updated);
            return OkOrNotFound(saved);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _roomService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Room not found." });
        return NoContent();
    }

    private IActionResult OkOrNotFound<T>(T? entity) =>
        entity is null ? NotFound(new { message = "Resource not found." }) : Ok(entity);

    private IActionResult HandleError(Exception ex) =>
        ex switch
        {
            ArgumentException => BadRequest(new { message = ex.Message }),
            InvalidOperationException => Conflict(new { message = ex.Message }),
            _ => StatusCode(500, new { message = "Unexpected server error.", detail = ex.Message })
        };
}
