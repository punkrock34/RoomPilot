using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using RoomPilot.Domain.Contract.Services;
using RoomPilot.Infrastructure.Data;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Domain.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await _context.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();

    public async Task<User?> GetByIdAsync(int id) =>
        await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User> CreateAsync(User user)
    {
        Validate(user);
        await EnsureEmailIsUniqueAsync(user.Email);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(int id, User updatedUser)
    {
        Validate(updatedUser);
        User? existingUser = await _context.Users.FindAsync(id);
        if (existingUser is null) return null;

        await EnsureEmailIsUniqueAsync(updatedUser.Email, id);

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;
        existingUser.Role = updatedUser.Role;

        if (!string.IsNullOrEmpty(updatedUser.PasswordHash))
            existingUser.PasswordHash = updatedUser.PasswordHash;

        await _context.SaveChangesAsync();
        return existingUser;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        User? existingUser = await _context.Users.FindAsync(id);
        if (existingUser is null) return false;

        _context.Users.Remove(existingUser);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void Validate(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Name))
            throw new ArgumentException("Name cannot be empty.");

        if (!IsValidEmail(user.Email))
            throw new ArgumentException("Invalid email format.");
    }

    private async Task EnsureEmailIsUniqueAsync(string email, int? excludeId = null)
    {
        bool exists = await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId.Value));

        if (exists)
            throw new InvalidOperationException("A user with this email already exists.");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            MailAddress addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
