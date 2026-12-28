using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Tests;

public class BookingServiceTests
{
    private static readonly DateTime Now = new(2027, 1, 11, 7, 0, 0);
    private static DateTime At(int hour, int minute = 0) => new(2027, 1, 11, hour, minute, 0);

    private readonly BookingService _service = new(new FakeRooms(), new FakeBookings(), () => Now);

    [Fact]
    public void Books_a_free_room()
    {
        var result = _service.Book("oak", "dana.levi", At(9), At(10), "Standup");

        Assert.True(result.Success);
        Assert.Single(_service.BookingsFor("oak"));
    }

    [Fact]
    public void Rejects_a_booking_that_overlaps_another()
    {
        _service.Book("oak", "dana.levi", At(9), At(10), "Standup");

        var result = _service.Book("oak", "yoav.katz", At(9, 30), At(10, 30), "Review");

        Assert.False(result.Success);
    }

    [Fact]
    public void Allows_a_booking_that_starts_when_another_ends()
    {
        _service.Book("oak", "dana.levi", At(9), At(10), "Standup");

        Assert.True(_service.Book("oak", "yoav.katz", At(10), At(11), "Review").Success);
    }

    [Theory]
    [InlineData(7, 0, 8, 0)]    // before opening
    [InlineData(17, 0, 18, 30)] // after closing
    [InlineData(9, 0, 14, 0)]   // longer than 4 hours
    [InlineData(9, 15, 10, 0)]  // not on a 30-minute slot
    public void Rejects_a_booking_that_breaks_the_rules(int h1, int m1, int h2, int m2)
    {
        Assert.False(_service.Book("oak", "dana.levi", At(h1, m1), At(h2, m2), "Meeting").Success);
    }

    [Fact]
    public void Rejects_a_room_that_does_not_exist()
    {
        Assert.False(_service.Book("willow", "dana.levi", At(9), At(10), "Standup").Success);
    }

    [Fact]
    public void Only_the_person_who_booked_can_cancel()
    {
        var booking = _service.Book("oak", "dana.levi", At(9), At(10), "Standup").Booking!;

        Assert.False(_service.Cancel(booking.Id, "yoav.katz").Success);
        Assert.True(_service.Cancel(booking.Id, "dana.levi").Success);
        Assert.Empty(_service.BookingsFor("oak"));
    }

    [Fact]
    public void Finds_free_rooms_with_enough_seats()
    {
        _service.Book("pine", "dana.levi", At(9), At(10), "Standup");

        var free = _service.FindFreeRooms(At(9), At(10), minCapacity: 6);

        Assert.DoesNotContain(free, r => r.Id == "pine");
        Assert.All(free, r => Assert.True(r.Capacity >= 6));
    }

    private class FakeRooms : IRoomRepository
    {
        private readonly List<Room> _rooms = [new("oak", "Oak", 4, 1), new("pine", "Pine", 6, 1), new("cedar", "Cedar", 8, 2)];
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
}
