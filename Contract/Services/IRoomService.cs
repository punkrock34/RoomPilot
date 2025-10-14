using RoomPilot.Models;

namespace RoomPilot.Contract.Services;

public interface IRoomService
{
    Task<IEnumerable<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<Room> CreateAsync(Room room);
    Task<Room?> UpdateAsync(int id, Room updatedRoom);
    Task<bool> DeleteAsync(int id);
}
