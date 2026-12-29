using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IEquipmentRepository
{
    IReadOnlyList<Equipment> GetAll();
    IReadOnlyList<RoomEquipment> GetAssignments();
    void SaveAssignment(RoomEquipment assignment);
}
