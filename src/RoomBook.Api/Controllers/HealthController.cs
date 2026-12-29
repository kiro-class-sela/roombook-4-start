using Microsoft.AspNetCore.Mvc;
using RoomBook.Core.Storage;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly IRoomRepository _rooms;

    public HealthController(IRoomRepository rooms) => _rooms = rooms;

    /// <summary>The service is healthy when it can read its rooms.</summary>
    [HttpGet]
    public IActionResult Get() =>
        _rooms.GetAll().Count > 0 ? Ok(new { status = "ok" }) : StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "no rooms" });
}
