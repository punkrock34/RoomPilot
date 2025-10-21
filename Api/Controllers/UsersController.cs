using System.Security.Cryptography;
using System.Text;
using Api.DataTransfer.Requests;
using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;
using RoomPilot.Domain.Contract.Services;
using RoomPilot.Domain.Entities;

namespace RoomPilot.Api.Controllers;

[ApiController]
[Route("api/users")]
[RequireRole("Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        IEnumerable<User> users = await _userService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        User? user = await _userService.GetByIdAsync(id);
        return OkOrNotFound(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] User user)
    {
        if (user is null)
            return BadRequest(new { message = "User payload cannot be null." });

        try
        {
            if (!string.IsNullOrEmpty(user.PasswordHash))
                user.PasswordHash = HashPassword(user.PasswordHash);

            User createdUser = await _userService.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpdateRequest request)
    {
        if (request is null)
            return BadRequest(new { message = "User payload cannot be null." });

        try
        {
            var currentUser = await _userService.GetByIdAsync(id);
            if (currentUser is null)
                return NotFound(new { message = "User not found." });

            currentUser.Name = request.Name;
            currentUser.Email = request.Email;
            currentUser.Role = request.Role;

            if (!string.IsNullOrEmpty(request.Password))
            {
                currentUser.PasswordHash = HashPassword(request.Password);
            }

            var updatedUser = await _userService.UpdateAsync(id, currentUser);
            return Ok(updatedUser);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        int? currentUserId = HttpContext.Session.GetInt32("UserId");

        if (currentUserId == id)
            return BadRequest(new { message = "You cannot delete your own account." });

        bool deleted = await _userService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "User not found." });
    }

    private IActionResult OkOrNotFound<T>(T? entity) =>
        entity is null ? NotFound(new { message = "Resource not found." }) : Ok(entity);

    private IActionResult HandleError(Exception ex) =>
        ex switch
        {
            ArgumentException => BadRequest(new { message = ex.Message }),
            InvalidOperationException => Conflict(new { message = ex.Message }),
            _ => StatusCode(500, new { message = "Unexpected server error.", detail = ex.Message })
        };

    private static string HashPassword(string password)
    {
        return Convert.ToBase64String(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password)));
    }
}
