using Microsoft.AspNetCore.Mvc;
using RoomPilot.Web.Attributes;

namespace RoomPilot.Controllers.View;

[RequireViewRole("Admin", "User")]
public class BookingsController : Controller
{
    public IActionResult Index() => View();
}
