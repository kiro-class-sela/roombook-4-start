using RoomBook.Core.Models;
using RoomBook.Core.Storage;

namespace RoomBook.Tests;

/// <summary>In-memory repositories shared by the newer test classes.</summary>
internal class MemoryRooms : IRoomRepository
{
    private readonly List<Room> _rooms = [new("oak", "Oak", 4, 1), new("pine", "Pine", 6, 1), new("cedar", "Cedar", 8, 2)];
    public IReadOnlyList<Room> GetAll() => _rooms;
    public Room? Find(string id) => _rooms.FirstOrDefault(r => r.Id == id);
}

internal class MemoryBookings : IBookingRepository
{
    private readonly List<Booking> _bookings = [];
    public IReadOnlyList<Booking> GetAll() => _bookings.ToList();
    public Booking? Find(Guid id) => _bookings.FirstOrDefault(b => b.Id == id);
    public void Add(Booking booking) => _bookings.Add(booking);
    public void Remove(Guid id) => _bookings.RemoveAll(b => b.Id == id);
}

internal class MemorySeries : IRecurringSeriesRepository
{
    private readonly List<RecurringSeries> _series = [];
    public IReadOnlyList<RecurringSeries> GetAll() => _series.ToList();
    public void Add(RecurringSeries series) => _series.Add(series);
}

internal class MemoryEquipment : IEquipmentRepository
{
    private readonly List<RoomEquipment> _assignments = [new("oak", "whiteboard", 1), new("cedar", "screen", 1)];
    public IReadOnlyList<Equipment> GetAll() => [new("whiteboard", "Whiteboard"), new("screen", "Wall screen"), new("projector", "Projector")];
    public IReadOnlyList<RoomEquipment> GetAssignments() => _assignments.ToList();
    public void SaveAssignment(RoomEquipment assignment)
    {
        _assignments.RemoveAll(a => a.RoomId == assignment.RoomId && a.EquipmentId == assignment.EquipmentId);
        if (assignment.Quantity > 0) _assignments.Add(assignment);
    }
}

internal class MemoryAudit : IAuditLog
{
    public List<AuditEntry> Entries { get; } = [];
    public void Record(string person, string action, string details) => Entries.Add(new AuditEntry(DateTime.MinValue, person, action, details));
    public IReadOnlyList<AuditEntry> Recent(int count) => Entries.Take(count).ToList();
}
