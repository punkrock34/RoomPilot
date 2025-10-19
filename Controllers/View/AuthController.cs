using Microsoft.AspNetCore.Mvc;

namespace RoomPilot.Controllers.View;

[Route("/")]
public class AuthController : Controller
{
    [HttpGet("signup")]
    public IActionResult SignUp()
    {
        return View();
    }

    [HttpGet("signin")]
    public IActionResult SignIn()
    {
        return View();
    }

    [HttpPost("signout")]
    [ValidateAntiForgeryToken]
    public new IActionResult SignOut()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete(".RoomPilot.Remember");
        return RedirectToAction("SignIn");
    }
}
