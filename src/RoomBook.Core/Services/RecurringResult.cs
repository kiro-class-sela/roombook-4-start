using RoomBook.Core.Models;

namespace RoomBook.Core.Services;

public record SkippedDate(DateTime Date, string Reason);

public record RecurringResult(RecurringSeries? Series, IReadOnlyList<Booking> Booked, IReadOnlyList<SkippedDate> Skipped, string? Error)
{
    public bool Success => Error is null;

    public static RecurringResult Fail(string error) => new(null, [], [], error);
}
