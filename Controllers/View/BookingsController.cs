using Microsoft.AspNetCore.Mvc;

namespace RoomPilot.Controllers.View;

public class BookingsController : Controller
{
    public IActionResult Index() => View();
}
