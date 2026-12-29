using RoomBook.Core.Services;

namespace RoomBook.Tests;

public class EquipmentServiceTests
{
    private readonly EquipmentService _service = new(new MemoryRooms(), new MemoryEquipment(), new MemoryAudit());

    [Fact]
    public void Finds_the_rooms_that_have_a_kind_of_equipment()
    {
        Assert.Single(_service.RoomsWith("screen"));
        Assert.Empty(_service.RoomsWith("projector"));
    }

    [Fact]
    public void Assigns_equipment_to_a_room()
    {
        Assert.True(_service.Assign("pine", "projector", 1, "tamar.shalev") is null);
        Assert.Single(_service.RoomsWith("projector"));
    }

    [Fact]
    public void A_quantity_of_zero_removes_the_equipment()
    {
        _service.Assign("oak", "whiteboard", 0, "tamar.shalev");

        Assert.Empty(_service.EquipmentOf("oak"));
    }

    [Fact]
    public void Rejects_a_room_or_equipment_that_does_not_exist()
    {
        Assert.False(_service.Assign("willow", "projector", 1, "tamar.shalev") is null);
        Assert.False(_service.Assign("oak", "laser", 1, "tamar.shalev") is null);
        Assert.False(_service.Assign("oak", "projector", -1, "tamar.shalev") is null);
    }
}
