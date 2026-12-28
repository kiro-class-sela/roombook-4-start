using Microsoft.AspNetCore.Mvc;
using RoomBook.Core.Models;
using RoomBook.Core.Services;

namespace RoomBook.Api.Controllers;

public record BookingRequest(string RoomId, string BookedBy, DateTime Start, DateTime End, string Title);

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _service;

    public BookingsController(BookingService service) => _service = service;

    [HttpGet]
    public IReadOnlyList<Booking> GetForRoom([FromQuery] string roomId) => _service.BookingsFor(roomId);

    [HttpPost]
    public IActionResult Book(BookingRequest request)
    {
        var result = _service.Book(request.RoomId, request.BookedBy, request.Start, request.End, request.Title);
        return result.Success ? Ok(result.Booking) : BadRequest(result.Error);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Cancel(Guid id, [FromQuery] string requestedBy)
    {
        var result = _service.Cancel(id, requestedBy);
        return result.Success ? NoContent() : BadRequest(result.Error);
    }
}
