using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomPilot.Infrastructure.Data;
using RoomPilot.Domain.Entities;
using RoomPilot.Api.DataTransfer.Requests;
using System.Security.Cryptography;
using System.Text;

namespace RoomPilot.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context) => _context = context;

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId is null)
            return Unauthorized();

        var user = await _context.Users.FindAsync(userId);
        if (user is null)
            return NotFound();

        return Ok(new { user.Id, user.Name, user.Email, user.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!IsValidRequest(request))
            return BadRequest(new { message = "Invalid login request." });

        var user = await FindUserAsync(request.Email);
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        SignInUser(user, request.Remember);

        return Ok(new { user.Id, user.Name, user.Email, user.Role });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!IsValidRequest(request) || string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Invalid registration request." });

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            return Conflict(new { message = "Email is already registered." });

        var newUser = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            Role = "User"
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(Register), new { newUser.Id, newUser.Name, newUser.Email, newUser.Role });
    }

    private static bool IsValidRequest(LoginRequest request) =>
        !string.IsNullOrWhiteSpace(request.Email) && !string.IsNullOrWhiteSpace(request.Password);

    private static bool IsValidRequest(RegisterRequest request) =>
        !string.IsNullOrWhiteSpace(request.Email) && !string.IsNullOrWhiteSpace(request.Password);

    private Task<User?> FindUserAsync(string email) =>
        _context.Users.FirstOrDefaultAsync(user => user.Email == email);

    private void SignInUser(User user, bool remember)
    {
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserRole", user.Role);

        if (!remember) return;
        CreateRememberCookie(user);
    }

    private void CreateRememberCookie(User user)
    {
        var token = $"{user.Id}:{user.PasswordHash[..8]}";
        Response.Cookies.Append(".RoomPilot.Remember", token, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Strict
        });
    }

    private static string HashPassword(string password)
        => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

    private static bool VerifyPassword(string password, string hash)
        => HashPassword(password) == hash;
}
