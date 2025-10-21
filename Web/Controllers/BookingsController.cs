using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;

namespace RoomPilot.Web.Controllers;

[Route("bookings")]
[RequireRole("Admin", "User")]
public class BookingsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("details/{id}")]
    public IActionResult Details() => View();

    [HttpGet("create")]
    public IActionResult Create() => View();

    [HttpGet("edit/{id}")]
    public IActionResult Edit() => View();
}
