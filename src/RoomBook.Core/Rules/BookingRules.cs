namespace RoomBook.Core.Rules;

/// <summary>The rules every booking must follow. Returns null when the booking is allowed.</summary>
public static class BookingRules
{
    public static readonly TimeSpan OpeningTime = TimeSpan.FromHours(8);
    public static readonly TimeSpan ClosingTime = TimeSpan.FromHours(18);
    public static readonly TimeSpan MaxDuration = TimeSpan.FromHours(4);
    public const int SlotMinutes = 30;

    public static string? Validate(DateTime start, DateTime end, DateTime now)
    {
        if (end <= start) return "The booking must end after it starts.";
        if (start < now) return "A booking cannot start in the past.";
        if (start.Date != end.Date) return "A booking must start and end on the same day.";
        if (!OnSlot(start) || !OnSlot(end)) return $"Bookings start and end on {SlotMinutes}-minute slots.";
        if (start.TimeOfDay < OpeningTime || end.TimeOfDay > ClosingTime) return "Rooms can be booked between 08:00 and 18:00.";
        if (end - start > MaxDuration) return "A booking cannot be longer than 4 hours.";
        return null;
    }

    private static bool OnSlot(DateTime time) => time.Minute % SlotMinutes == 0 && time.Second == 0;
}
