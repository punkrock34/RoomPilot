using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;

namespace RoomPilot.Web.Controllers;

[RequireRole("Admin", "User")]
[Route("rooms")]
public class RoomsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("details/{id}")]
    public IActionResult Details() => View();

    [HttpGet("create")]
    [RequireRole("Admin")]
    public IActionResult Create() => View();

    [HttpGet("edit/{id}")]
    [RequireRole("Admin")]
    public IActionResult Edit() => View();
}
