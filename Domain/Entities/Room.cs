using System.Text.Json.Serialization;

namespace RoomPilot.Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }

    [JsonIgnore]
    public ICollection<Booking>? Bookings { get; set; }
}
