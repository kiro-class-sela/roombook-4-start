using Microsoft.AspNetCore.Mvc;
using RoomBook.Api.Contracts;
using RoomBook.Core.Models;
using RoomBook.Core.Services;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api/series")]
public class RecurringBookingsController : ControllerBase
{
    private readonly RecurringBookingService _service;

    public RecurringBookingsController(RecurringBookingService service) => _service = service;

    [HttpGet]
    public IReadOnlyList<RecurringSeries> GetOf([FromQuery] string person) => _service.SeriesOf(person);

    [HttpPost]
    public IActionResult Create(RecurringSeriesRequest request)
    {
        var result = _service.Create(request.RoomId, request.BookedBy, request.Title, request.Day,
            request.StartTime, request.EndTime, request.FirstDate, request.LastDate);
        return result.Success ? Ok(result) : BadRequest(result.Error);
    }
}
