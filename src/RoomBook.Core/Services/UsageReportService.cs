using RoomBook.Core.Models;
using RoomBook.Core.Rules;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

public class UsageReportService
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;

    public UsageReportService(IRoomRepository rooms, IBookingRepository bookings)
    {
        _rooms = rooms;
        _bookings = bookings;
    }

    /// <summary>Usage of every room for whole days, from the first day to the last day, both included.</summary>
    public IReadOnlyList<UsageRow> Report(DateTime from, DateTime to)
    {
        var days = (to.Date - from.Date).Days + 1;
        if (days < 1) return [];

        var bookableHours = days * (BookingRules.ClosingTime - BookingRules.OpeningTime).TotalHours;
        var inRange = _bookings.GetAll().Where(b => b.Start.Date >= from.Date && b.Start.Date <= to.Date).ToList();

        return _rooms.GetAll()
            .Select(room =>
            {
                var bookings = inRange.Where(b => b.RoomId == room.Id).ToList();
                var hours = bookings.Sum(b => (b.End - b.Start).TotalHours);
                return new UsageRow(room.Id, room.Name, room.Capacity, bookings.Count, Math.Round(hours, 1), Math.Round(hours / bookableHours, 2));
            })
            .OrderByDescending(row => row.BookedHours)
            .ToList();
    }
}
