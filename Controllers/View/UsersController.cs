using Microsoft.AspNetCore.Mvc;

namespace RoomPilot.Controllers.View;

public class UsersController : Controller
{
    public IActionResult Index() => View();
}
