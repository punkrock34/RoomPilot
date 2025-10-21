using System.Security.Cryptography;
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
    public async Task<IActionResult> Update(int id, [FromBody] User updatedUser)
    {
        if (updatedUser is null)
            return BadRequest(new { message = "User payload cannot be null." });

        try
        {
            User? savedUser = await _userService.UpdateAsync(id, updatedUser);
            return OkOrNotFound(savedUser);
        }
        catch (Exception ex)
        {
            return HandleError(ex);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _userService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "User not found." });
        return NoContent();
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
