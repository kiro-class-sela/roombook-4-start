using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public class JsonEquipmentRepository : IEquipmentRepository
{
    private readonly JsonListFile<Equipment> _equipment;
    private readonly JsonListFile<RoomEquipment> _assignments;

    public JsonEquipmentRepository(string equipmentPath, string assignmentsPath)
    {
        _equipment = new JsonListFile<Equipment>(equipmentPath);
        _assignments = new JsonListFile<RoomEquipment>(assignmentsPath);
    }

    public IReadOnlyList<Equipment> GetAll() => _equipment.Read();

    public IReadOnlyList<RoomEquipment> GetAssignments() => _assignments.Read();

    public void SaveAssignment(RoomEquipment assignment) =>
        _assignments.Update(items =>
        {
            items.RemoveAll(a => a.RoomId == assignment.RoomId && a.EquipmentId == assignment.EquipmentId);
            if (assignment.Quantity > 0) items.Add(assignment);
        });
}
