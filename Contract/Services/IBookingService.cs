using RoomPilot.Models;

namespace RoomPilot.Contract.Services;

public interface IBookingService
{
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<IEnumerable<Booking>> GetByRoomAsync(int roomId);
    Task<IEnumerable<Booking>> GetByUserAsync(int userId);

    Task<Booking> CreateAsync(Booking booking);
    Task<Booking?> UpdateAsync(int id, Booking updated);
    Task<bool> DeleteAsync(int id);

    /// <summary>Returns true if no overlap exists for the given room/timeframe.</summary>
    Task<bool> IsRoomAvailableAsync(int roomId, DateTime start, DateTime end, int? excludeBookingId = null);
}
