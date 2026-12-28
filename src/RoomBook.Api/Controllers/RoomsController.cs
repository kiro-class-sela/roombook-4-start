using Microsoft.AspNetCore.Mvc;
using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomRepository _rooms;
    private readonly BookingService _service;

    public RoomsController(IRoomRepository rooms, BookingService service)
    {
        _rooms = rooms;
        _service = service;
    }

    [HttpGet]
    public IReadOnlyList<Room> GetAll() => _rooms.GetAll();

    [HttpGet("{id}")]
    public ActionResult<Room> GetById(string id) =>
        _rooms.Find(id) is { } room ? room : NotFound();

    [HttpGet("free")]
    public IReadOnlyList<Room> GetFree([FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int capacity = 1) =>
        _service.FindFreeRooms(start, end, capacity);
}
