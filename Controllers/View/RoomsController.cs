using Microsoft.AspNetCore.Mvc;

namespace RoomPilot.Controllers.View;

public class RoomsController : Controller
{
    public IActionResult Index() => View();
}
