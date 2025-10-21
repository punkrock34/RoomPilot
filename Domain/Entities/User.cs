using System.Text.Json.Serialization;

namespace RoomPilot.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";

    [JsonIgnore]
    public ICollection<Booking>? Bookings { get; set; }
}
