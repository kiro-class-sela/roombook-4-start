using Microsoft.AspNetCore.Mvc;
using RoomBook.Api.Contracts;
using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api")]
public class EquipmentController : ControllerBase
{
    private readonly EquipmentService _service;
    private readonly IEquipmentRepository _equipment;

    public EquipmentController(EquipmentService service, IEquipmentRepository equipment)
    {
        _service = service;
        _equipment = equipment;
    }

    [HttpGet("equipment")]
    public IReadOnlyList<Equipment> GetAll() => _equipment.GetAll();

    [HttpGet("equipment/{id}/rooms")]
    public IReadOnlyList<Room> GetRoomsWith(string id) => _service.RoomsWith(id);

    [HttpGet("rooms/{roomId}/equipment")]
    public IReadOnlyList<RoomEquipment> GetEquipmentOf(string roomId) => _service.EquipmentOf(roomId);

    [HttpPut("rooms/{roomId}/equipment")]
    public IActionResult Assign(string roomId, EquipmentAssignmentRequest request)
    {
        var error = _service.Assign(roomId, request.EquipmentId, request.Quantity, request.ChangedBy);
        return error is null ? NoContent() : BadRequest(error);
    }
}
