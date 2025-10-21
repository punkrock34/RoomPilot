using Microsoft.AspNetCore.Mvc;
using RoomPilot.Api.Attributes;

namespace RoomPilot.Web.Controllers;

[RequireRole("Admin")]
[Route("users")]
public class UsersController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("create")]
    public IActionResult Create() => View();

    [HttpGet("edit/{id}")]
    public IActionResult Edit() => View();

    [HttpGet("details/{id}")]
    public IActionResult Details() => View();
}
