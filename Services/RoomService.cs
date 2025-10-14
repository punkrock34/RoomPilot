using Microsoft.EntityFrameworkCore;
using RoomPilot.Contract.Services;
using RoomPilot.Data;
using RoomPilot.Models;

namespace RoomPilot.Services;

public class RoomService : IRoomService
{
    private readonly AppDbContext _context;

    public RoomService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Room>> GetAllAsync() =>
        await _context.Rooms.AsNoTracking().OrderBy(r => r.Id).ToListAsync();

    public async Task<Room?> GetByIdAsync(int id) =>
        await _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Room> CreateAsync(Room room)
    {
        Validate(room);
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task<Room?> UpdateAsync(int id, Room updatedRoom)
    {
        Validate(updatedRoom);
        Room? existingRoom = await _context.Rooms.FindAsync(id);
        if (existingRoom is null) return null;

        existingRoom.Name = updatedRoom.Name;
        existingRoom.Capacity = updatedRoom.Capacity;
        await _context.SaveChangesAsync();
        return existingRoom;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Room? existingRoom = await _context.Rooms.FindAsync(id);
        if (existingRoom is null) return false;

        _context.Rooms.Remove(existingRoom);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void Validate(Room room)
    {
        if (string.IsNullOrWhiteSpace(room.Name))
            throw new ArgumentException("Room name cannot be empty.", nameof(room.Name));

        if (room.Capacity <= 0)
            throw new ArgumentException("Room capacity must be greater than zero.", nameof(room.Capacity));
    }
}
