using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;
using RoomPilot.Api.DataTransfer.Response;
using RoomPilot.Domain.Contract.Services;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[RequireRole("Admin", "User")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    private const string PayloadNullMessage = "Payload cannot be null.";
    private const string BookingNotFoundMessage = "Booking not found.";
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

        var bookings = await _bookingService.GetAllAsync();

        var result = bookings
            .Select(ToResponse)
            .OrderBy(b => b.StartDate)
            .ToList();

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
            result = result.Where(b => b.UserId == userId.Value).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking is null)
            return NotFound(new { message = BookingNotFoundMessage });

        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            booking.UserId != userId)
            return Forbid();

        return Ok(ToResponse(booking));
    }

    [HttpGet("/api/rooms/{roomId}/bookings")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        var bookings = await _bookingService.GetByRoomAsync(roomId);
        var responses = bookings.Select(ToResponse).ToList();

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
            responses = responses.Where(b => b.UserId == userId.Value).ToList();

        return Ok(responses);
    }

    [HttpGet("/api/users/{someUserId}/bookings")]
    public async Task<IActionResult> GetByUser(int someUserId)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId != someUserId)
            return Forbid();

        var bookings = await _bookingService.GetByUserAsync(someUserId);
        return Ok(bookings.Select(ToResponse));
    }

    [HttpGet("unavailable/{roomId}")]
    public async Task<IActionResult> GetUnavailableRanges(int roomId)
    {
        var bookings = await _bookingService.GetByRoomAsync(roomId);

        var ranges = bookings.Select(b => new
        {
            id = b.Id,
            start = b.StartDate.Date,
            end = b.EndDate.Date.AddDays(1).AddSeconds(-1)
        });

        return Ok(ranges);
    }

    [HttpGet("availability")]
    public async Task<IActionResult> CheckAvailability(
        [FromQuery] int roomId,
        [FromQuery] DateTime start,
        [FromQuery] DateTime end)
    {
        bool available = await _bookingService.IsRoomAvailableAsync(roomId, start, end);
        return Ok(new { roomId, start, end, available });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Booking booking)
    {
        if (booking is null)
            return BadRequest(new { message = PayloadNullMessage });

        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true && userId.HasValue)
            booking.UserId = userId.Value;

        var created = await _bookingService.CreateAsync(booking);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToResponse(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Booking updated)
    {
        if (updated is null)
            return BadRequest(new { message = PayloadNullMessage });

        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        var existing = await _bookingService.GetByIdAsync(id);
        if (existing is null)
            return NotFound(new { message = BookingNotFoundMessage });

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            existing.UserId != userId)
            return Forbid();

        var saved = await _bookingService.UpdateAsync(id, updated);
        return saved is null
            ? NotFound(new { message = BookingNotFoundMessage })
            : Ok(ToResponse(saved));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        string? role = HttpContext.Session.GetString(SessionRoleKey);
        int? userId = HttpContext.Session.GetInt32(SessionUserIdKey);

        var booking = await _bookingService.GetByIdAsync(id);
        if (booking is null)
            return NotFound(new { message = BookingNotFoundMessage });

        if (role?.Equals(RoleUser, StringComparison.OrdinalIgnoreCase) == true &&
            booking.UserId != userId)
            return Forbid();

        bool deleted = await _bookingService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = BookingNotFoundMessage });
    }

    private static BookingResponse ToResponse(Booking b) => new()
    {
        Id = b.Id,
        UserId = b.UserId,
        UserName = b.User?.Name ?? string.Empty,
        RoomId = b.RoomId,
        RoomName = b.Room?.Name ?? string.Empty,
        StartDate = b.StartDate,
        EndDate = b.EndDate
    };
}
