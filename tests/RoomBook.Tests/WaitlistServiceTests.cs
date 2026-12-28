using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Tests;

public class WaitlistServiceTests
{
    private static DateTime At(int hour, int minute = 0) => new(2027, 1, 11, hour, minute, 0);

    private DateTime _now = new(2027, 1, 11, 7, 0, 0);
    private readonly WaitlistService _waitlist;

    public WaitlistServiceTests()
    {
        var rooms = new FakeRooms();
        var bookings = new FakeBookings();
        var booking = new BookingService(rooms, bookings, () => _now);
        foreach (var room in rooms.GetAll())
            booking.Book(room.Id, "dana.levi", At(9), At(10), "Taken");
        _waitlist = new WaitlistService(rooms, bookings, new FakeWaitlist(), () => _now);
    }

    [Fact]
    public void Joins_the_end_of_the_waitlist_of_a_booked_room()
    {
        _waitlist.Join("oak", "yoav.katz", At(9), At(10));
        _now = _now.AddMinutes(1);
        _waitlist.Join("oak", "noa.barak", At(9), At(10));

        var list = _waitlist.WaitlistFor("oak", At(9), At(10));

        Assert.True(list.Count == 2);
        Assert.True(list[0].Person == "yoav.katz" && list[1].Person == "noa.barak");
    }

    [Fact]
    public void Rejects_joining_when_the_room_is_free()
    {
        Assert.False(_waitlist.Join("oak", "yoav.katz", At(11), At(12)).Success);
    }

    [Fact]
    public void Rejects_joining_the_same_waitlist_twice()
    {
        _waitlist.Join("oak", "yoav.katz", At(9), At(10));

        Assert.False(_waitlist.Join("oak", "yoav.katz", At(9), At(10)).Success);
    }

    [Fact]
    public void Rejects_a_fourth_room_for_the_same_time_range()
    {
        foreach (var room in new[] { "oak", "pine", "cedar" })
            Assert.True(_waitlist.Join(room, "yoav.katz", At(9), At(10)).Success);

        Assert.False(_waitlist.Join("olive", "yoav.katz", At(9), At(10)).Success);
    }

    [Fact]
    public void Rejects_a_time_range_that_breaks_a_booking_rule()
    {
        Assert.False(_waitlist.Join("oak", "yoav.katz", At(9, 15), At(10)).Success);
    }

    [Fact]
    public void Leaves_a_waitlist()
    {
        var entry = _waitlist.Join("oak", "yoav.katz", At(9), At(10)).Entry!;

        Assert.False(_waitlist.Leave(entry.Id, "noa.barak").Success);
        Assert.True(_waitlist.Leave(entry.Id, "yoav.katz").Success);
        Assert.Empty(_waitlist.WaitlistFor("oak", At(9), At(10)));
    }

    private class FakeRooms : IRoomRepository
    {
        private readonly List<Room> _rooms = [new("oak", "Oak", 4, 1), new("pine", "Pine", 6, 1), new("cedar", "Cedar", 8, 2), new("olive", "Olive", 10, 2)];
        public IReadOnlyList<Room> GetAll() => _rooms;
        public Room? Find(string id) => _rooms.FirstOrDefault(r => r.Id == id);
    }

    private class FakeBookings : IBookingRepository
    {
        private readonly List<Booking> _bookings = [];
        public IReadOnlyList<Booking> GetAll() => _bookings.ToList();
        public Booking? Find(Guid id) => _bookings.FirstOrDefault(b => b.Id == id);
        public void Add(Booking booking) => _bookings.Add(booking);
        public void Remove(Guid id) => _bookings.RemoveAll(b => b.Id == id);
    }

    private class FakeWaitlist : IWaitlistRepository
    {
        private readonly List<WaitlistEntry> _entries = [];
        public IReadOnlyList<WaitlistEntry> GetAll() => _entries.ToList();
        public void Add(WaitlistEntry entry) => _entries.Add(entry);
        public void Remove(Guid id) => _entries.RemoveAll(e => e.Id == id);
    }
}
