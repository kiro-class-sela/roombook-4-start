using RoomBook.Core.Models;
using RoomBook.Core.Rules;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

public class WaitlistService
{
    public const int MaxRoomsPerTimeRange = 3;

    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly IWaitlistRepository _waitlist;
    private readonly Func<DateTime> _now;

    public WaitlistService(IRoomRepository rooms, IBookingRepository bookings, IWaitlistRepository waitlist, Func<DateTime>? now = null)
    {
        _rooms = rooms;
        _bookings = bookings;
        _waitlist = waitlist;
        _now = now ?? (() => DateTime.Now);
    }

    public WaitlistResult Join(string roomId, string person, DateTime start, DateTime end)
    {
        if (string.IsNullOrWhiteSpace(person)) return WaitlistResult.Fail("A waitlist entry needs the name of the person.");
        if (_rooms.Find(roomId) is null) return WaitlistResult.Fail($"Room '{roomId}' does not exist.");

        var error = BookingRules.Validate(start, end, _now());
        if (error is not null) return WaitlistResult.Fail(error);

        if (!_bookings.GetAll().Any(b => b.RoomId == roomId && b.Overlaps(start, end)))
            return WaitlistResult.Fail("The room is free at that time. Book it instead of joining the waitlist.");

        var mine = _waitlist.GetAll().Where(e => IsPerson(e, person) && e.Start == start && e.End == end).ToList();
        if (mine.Any(e => e.RoomId == roomId)) return WaitlistResult.Fail("You are already on this waitlist.");
        if (mine.Count >= MaxRoomsPerTimeRange)
            return WaitlistResult.Fail($"You can wait for at most {MaxRoomsPerTimeRange} rooms for the same time range.");

        var entry = new WaitlistEntry(Guid.NewGuid(), roomId, person, start, end, _now());
        _waitlist.Add(entry);
        return WaitlistResult.Ok(entry);
    }

    public WaitlistResult Leave(Guid entryId, string person)
    {
        var entry = _waitlist.GetAll().FirstOrDefault(e => e.Id == entryId && IsPerson(e, person));
        if (entry is null) return WaitlistResult.Fail("You are not on this waitlist.");

        _waitlist.Remove(entryId);
        return WaitlistResult.Ok(entry);
    }

    public IReadOnlyList<WaitlistEntry> WaitlistFor(string roomId, DateTime start, DateTime end) =>
        _waitlist.GetAll().Where(e => e.RoomId == roomId && e.Start == start && e.End == end).OrderBy(e => e.JoinedAt).ToList();

    private static bool IsPerson(WaitlistEntry entry, string person) =>
        string.Equals(entry.Person, person, StringComparison.OrdinalIgnoreCase);
}
