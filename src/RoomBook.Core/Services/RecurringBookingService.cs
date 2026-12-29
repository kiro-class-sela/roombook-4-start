using RoomBook.Core.Models;
using RoomBook.Core.Rules;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

/// <summary>Books a weekly series. Every meeting of the series is an ordinary booking and follows the booking rules.</summary>
public class RecurringBookingService
{
    private readonly BookingService _bookings;
    private readonly IRecurringSeriesRepository _series;
    private readonly IAuditLog _audit;

    public RecurringBookingService(BookingService bookings, IRecurringSeriesRepository series, IAuditLog audit)
    {
        _bookings = bookings;
        _series = series;
        _audit = audit;
    }

    public RecurringResult Create(string roomId, string bookedBy, string title, DayOfWeek day,
        TimeSpan startTime, TimeSpan endTime, DateTime firstDate, DateTime lastDate)
    {
        var error = RecurrenceRules.Validate(day, firstDate, lastDate);
        if (error is not null) return RecurringResult.Fail(error);

        var booked = new List<Booking>();
        var skipped = new List<SkippedDate>();
        foreach (var date in RecurrenceRules.Occurrences(day, firstDate, lastDate))
        {
            var result = _bookings.Book(roomId, bookedBy, date + startTime, date + endTime, title);
            if (result.Success) booked.Add(result.Booking!);
            else skipped.Add(new SkippedDate(date, result.Error!));
        }

        // A series in which no meeting could be booked is not saved.
        if (booked.Count == 0) return RecurringResult.Fail(skipped[0].Reason);

        var series = new RecurringSeries(Guid.NewGuid(), roomId, bookedBy, title, day, startTime, endTime, firstDate.Date, lastDate.Date);
        _series.Add(series);
        _audit.Record(bookedBy, "series-created", $"{roomId}: {booked.Count} booked, {skipped.Count} skipped");
        return new RecurringResult(series, booked, skipped, null);
    }

    public IReadOnlyList<RecurringSeries> SeriesOf(string person) =>
        _series.GetAll().Where(s => string.Equals(s.BookedBy, person, StringComparison.OrdinalIgnoreCase)).ToList();
}
