using Microsoft.EntityFrameworkCore;
using RoomPilot.Domain.Contract.Services;
using RoomPilot.Infrastructure.Data;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Domain.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Booking>> GetAllAsync() =>
        await BaseQuery()
            .OrderBy(b => b.StartDate)
            .ToListAsync();

    public async Task<Booking?> GetByIdAsync(int id) =>
        await BaseQuery()
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Booking>> GetByRoomAsync(int roomId) =>
        await BaseQuery()
            .Where(b => b.RoomId == roomId)
            .OrderBy(b => b.StartDate)
            .ToListAsync();

    public async Task<IEnumerable<Booking>> GetByUserAsync(int userId) =>
        await BaseQuery()
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.StartDate)
            .ToListAsync();

    public async Task<Booking> CreateAsync(Booking booking)
    {
        await ValidateBookingAsync(booking);

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return booking;
    }

    public async Task<Booking?> UpdateAsync(int id, Booking updatedBooking)
    {
        Booking? existingBooking = await _context.Bookings.FindAsync(id);
        if (existingBooking is null) return null;

        await ValidateBookingAsync(updatedBooking, id);

        UpdateFields(existingBooking, updatedBooking);

        await _context.SaveChangesAsync();
        return existingBooking;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Booking? existingBooking = await _context.Bookings.FindAsync(id);
        if (existingBooking is null) return false;

        _context.Bookings.Remove(existingBooking);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null)
    {
        ValidateRange(start, end);

        bool overlaps = await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.RoomId == roomId &&
                (excludeBookingId == null || b.Id != excludeBookingId.Value) &&
                b.StartDate < end && b.EndDate > start)
            .AnyAsync();

        return !overlaps;
    }

    private IQueryable<Booking> BaseQuery() =>
        _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Room);

    private async Task ValidateBookingAsync(Booking booking, int? excludeBookingId = null)
    {
        ValidateRange(booking.StartDate, booking.EndDate);
        await EnsureForeignKeysExistAsync(booking);
        await EnsureRoomAvailabilityAsync(booking, excludeBookingId);
    }

    private async Task EnsureForeignKeysExistAsync(Booking booking)
    {
        if (!await _context.Rooms.AnyAsync(r => r.Id == booking.RoomId))
            throw new InvalidOperationException("Room does not exist.");

        if (!await _context.Users.AnyAsync(u => u.Id == booking.UserId))
            throw new InvalidOperationException("User does not exist.");
    }

    private async Task EnsureRoomAvailabilityAsync(Booking booking, int? excludeBookingId)
    {
        if (!await IsRoomAvailableAsync(booking.RoomId, booking.StartDate, booking.EndDate, excludeBookingId))
            throw new InvalidOperationException("Room is already booked for the selected interval.");
    }

    private static void UpdateFields(Booking target, Booking source)
    {
        target.UserId = source.UserId;
        target.RoomId = source.RoomId;
        target.StartDate = source.StartDate;
        target.EndDate = source.EndDate;
    }

    private static void ValidateRange(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new ArgumentException("End date must be after start date.");
    }
}
