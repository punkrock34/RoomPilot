using Microsoft.EntityFrameworkCore;
using RoomPilot.Contract.Services;
using RoomPilot.Data;
using RoomPilot.Models;

namespace RoomPilot.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> CreateAsync(User user)
    {
        if (!IsValidEmail(user.Email))
            throw new ArgumentException("Invalid email format.", nameof(user.Email));

        if (await IsEmailTakenAsync(user.Email))
            throw new InvalidOperationException("A user with this email already exists.");

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(int id, User updatedUser)
    {
        var existingUser = await _context.Users.FindAsync(id);
        if (existingUser == null) return null;

        if (!IsValidEmail(updatedUser.Email))
            throw new ArgumentException("Invalid email format.", nameof(updatedUser.Email));

        if (await IsEmailTakenAsync(updatedUser.Email, id))
            throw new InvalidOperationException("A user with this email already exists.");

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;

        await _context.SaveChangesAsync();
        return existingUser;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task<bool> IsEmailTakenAsync(string email, int? excludeUserId = null)
    {
        return await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Email == email && (!excludeUserId.HasValue || u.Id != excludeUserId.Value));
    }
}
