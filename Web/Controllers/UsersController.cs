using Microsoft.AspNetCore.Mvc;
using RoomPilot.Web.Attributes;

namespace RoomPilot.Controllers.View;

[RequireViewRole("Admin")]
public class UsersController : Controller
{
    public IActionResult Index() => View();
}
