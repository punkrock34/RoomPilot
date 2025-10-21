
namespace Api.DataTransfer.Requests;

public class UserUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; } = null;
    public string Role { get; set; } = "User";
}