using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;

namespace RoomPilot.Web.Controllers;

[RequireRole("Admin")]
[Route("users")]
public class UsersController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet("edit/{id}")]
    public IActionResult Edit()
    {
        return View();
    }

    [HttpGet("details/{id}")]
    public IActionResult Details()
    {
        return View();
    }
}
