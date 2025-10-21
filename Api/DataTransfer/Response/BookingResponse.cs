namespace RoomPilot.Api.DataTransfer.Response;

public class BookingResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
