using RoomBook.Core.Models;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

public class EquipmentService
{
    private readonly IRoomRepository _rooms;
    private readonly IEquipmentRepository _equipment;
    private readonly IAuditLog _audit;

    public EquipmentService(IRoomRepository rooms, IEquipmentRepository equipment, IAuditLog audit)
    {
        _rooms = rooms;
        _equipment = equipment;
        _audit = audit;
    }

    public IReadOnlyList<RoomEquipment> EquipmentOf(string roomId) =>
        _equipment.GetAssignments().Where(a => a.RoomId == roomId).ToList();

    public IReadOnlyList<Room> RoomsWith(string equipmentId)
    {
        var roomIds = _equipment.GetAssignments().Where(a => a.EquipmentId == equipmentId).Select(a => a.RoomId).ToHashSet();
        return _rooms.GetAll().Where(r => roomIds.Contains(r.Id)).OrderBy(r => r.Capacity).ToList();
    }

    /// <summary>Sets how many units a room has. Zero removes the equipment from the room. Returns an error, or null.</summary>
    public string? Assign(string roomId, string equipmentId, int quantity, string changedBy)
    {
        if (_rooms.Find(roomId) is null) return $"Room '{roomId}' does not exist.";
        if (_equipment.GetAll().All(e => e.Id != equipmentId)) return $"Equipment '{equipmentId}' does not exist.";
        if (quantity < 0) return "The quantity cannot be negative.";

        _equipment.SaveAssignment(new RoomEquipment(roomId, equipmentId, quantity));
        _audit.Record(changedBy, "equipment-assigned", $"{roomId}: {equipmentId} x {quantity}");
        return null;
    }
}
