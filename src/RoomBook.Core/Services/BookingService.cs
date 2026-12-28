using RoomBook.Core.Models;
using RoomBook.Core.Rules;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

public class BookingService
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly Func<DateTime> _now;

    public BookingService(IRoomRepository rooms, IBookingRepository bookings, Func<DateTime>? now = null)
    {
        _rooms = rooms;
        _bookings = bookings;
        _now = now ?? (() => DateTime.Now);
    }

    public BookingResult Book(string roomId, string bookedBy, DateTime start, DateTime end, string title)
    {
        if (string.IsNullOrWhiteSpace(bookedBy)) return BookingResult.Fail("A booking needs the name of the person who booked it.");
        if (_rooms.Find(roomId) is null) return BookingResult.Fail($"Room '{roomId}' does not exist.");

        var error = BookingRules.Validate(start, end, _now());
        if (error is not null) return BookingResult.Fail(error);

        if (BookingsFor(roomId).Any(b => b.Overlaps(start, end)))
            return BookingResult.Fail("The room is already booked at that time.");

        var booking = new Booking(Guid.NewGuid(), roomId, bookedBy, start, end, title);
        _bookings.Add(booking);
        return BookingResult.Ok(booking);
    }

    public BookingResult Cancel(Guid bookingId, string requestedBy)
    {
        var booking = _bookings.Find(bookingId);
        if (booking is null) return BookingResult.Fail("The booking does not exist.");
        if (!string.Equals(booking.BookedBy, requestedBy, StringComparison.OrdinalIgnoreCase))
            return BookingResult.Fail("Only the person who made the booking can cancel it.");
        if (booking.Start <= _now()) return BookingResult.Fail("A booking that has already started cannot be cancelled.");

        _bookings.Remove(bookingId);
        return BookingResult.Ok(booking);
    }

    public IReadOnlyList<Booking> BookingsFor(string roomId) =>
        _bookings.GetAll().Where(b => b.RoomId == roomId).OrderBy(b => b.Start).ToList();

    public IReadOnlyList<Room> FindFreeRooms(DateTime start, DateTime end, int minCapacity = 1)
    {
        var all = _bookings.GetAll();
        return _rooms.GetAll()
            .Where(r => r.Capacity >= minCapacity)
            .Where(r => !all.Any(b => b.RoomId == r.Id && b.Overlaps(start, end)))
            .OrderBy(r => r.Capacity)
            .ToList();
    }
}
