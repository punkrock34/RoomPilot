using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;
using RoomPilot.Domain.Contract.Services;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[RequireRole("Admin", "User")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private const string SessionRoleKey = "UserRole";
    private const string SessionUserIdKey = "UserId";
    private const string RoleUser = "User";

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
            return Ok(await _bookingService.GetByUserAsync(userId.Value));

        return Ok(await _bookingService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking is null) return NotFound();

        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            booking.UserId != userId)
            return Forbid();

        return Ok(booking);
    }

    [HttpGet("/api/rooms/{roomId}/bookings")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        var bookings = await _bookingService.GetByRoomAsync(roomId);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
        {
            var userBookings = bookings.Where(b => b.UserId == userId.Value);
            return Ok(userBookings);
        }
        
        return Ok(bookings);
    }

    [HttpGet("/api/users/{someUserId}/bookings")]
    public async Task<IActionResult> GetByUser(int someUserId)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            userId != someUserId)
            return Forbid();

        return Ok(await _bookingService.GetByUserAsync(someUserId));
    }

    [HttpGet("availability")]
    public async Task<IActionResult> CheckAvailability([FromQuery] int roomId, [FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        bool available = await _bookingService.IsRoomAvailableAsync(roomId, start, end);
        return Ok(new { roomId, start, end, available });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Booking booking)
    {
        if (booking is null) return BadRequest(new { message = "Payload cannot be null." });

        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
            booking.UserId = userId.Value;

        var created = await _bookingService.CreateAsync(booking);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [RequireRole("Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Booking updated)
    {
        if (updated is null) return BadRequest(new { message = "Payload cannot be null." });

        var saved = await _bookingService.UpdateAsync(id, updated);
        return saved is null ? NotFound(new { message = "Resource not found." }) : Ok(saved);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        var booking = await _bookingService.GetByIdAsync(id);
        if (booking is null) return NotFound(new { message = "Booking not found." });

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            booking.UserId != userId)
            return Forbid();

        bool deleted = await _bookingService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "Booking not found." });
    }
}
