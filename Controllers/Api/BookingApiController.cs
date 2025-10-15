using Microsoft.AspNetCore.Mvc;
using RoomPilot.Contract.Services;
using RoomPilot.Models;

namespace RoomPilot.Controllers.Api;

[ApiController]
[Route("api/booking")]
public class BookingApiController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingApiController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        IEnumerable<Booking> bookings = await _bookingService.GetAllAsync();
        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        Booking? booking = await _bookingService.GetByIdAsync(id);
        return OkOrNotFound(booking);
    }

    [HttpGet("/api/rooms/{roomId}/bookings")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        IEnumerable<Booking> bookings = await _bookingService.GetByRoomAsync(roomId);
        return Ok(bookings);
    }

    [HttpGet("/api/users/{userId}/bookings")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        IEnumerable<Booking> bookings = await _bookingService.GetByUserAsync(userId);
        return Ok(bookings);
    }

    [HttpGet("availability")]
    public async Task<IActionResult> CheckAvailability([FromQuery] int roomId, [FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        try
        {
            bool available = await _bookingService.IsRoomAvailableAsync(roomId, start, end);
            return Ok(new { roomId, start, end, available });
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Booking booking)
    {
        if (booking is null)
            return BadRequest(new { message = "Payload cannot be null." });

        try
        {
            Booking? created = await _bookingService.CreateAsync(booking);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Booking updated)
    {
        if (updated is null)
            return BadRequest(new { message = "Payload cannot be null." });

        try
        {
            Booking? saved = await _bookingService.UpdateAsync(id, updated);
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
        bool deleted = await _bookingService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Booking not found." });
        return NoContent();
    }

    private IActionResult OkOrNotFound<T>(T? entity)
    {
        return entity is null ? NotFound(new { message = "Resource not found." }) : Ok(entity);
    }

    private IActionResult HandleError(Exception ex)
    {
        return ex switch
        {
            ArgumentException => BadRequest(new { message = ex.Message }),
            InvalidOperationException => Conflict(new { message = ex.Message }),
            _ => StatusCode(500, new { message = "Unexpected server error.", detail = ex.Message })
        };
    }
}
