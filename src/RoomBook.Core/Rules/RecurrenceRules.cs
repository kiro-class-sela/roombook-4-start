namespace RoomBook.Core.Rules;

/// <summary>The rules of a weekly series. Returns null when the series is allowed.</summary>
public static class RecurrenceRules
{
    public const int MaxWeeks = 12;

    // The office works Sunday to Thursday.
    public static readonly DayOfWeek[] WorkingDays =
        [DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday];

    public static string? Validate(DayOfWeek day, DateTime firstDate, DateTime lastDate)
    {
        if (!WorkingDays.Contains(day)) return "A series can only be on a working day, Sunday to Thursday.";
        if (lastDate.Date < firstDate.Date) return "The series must end after it starts.";
        if ((lastDate.Date - firstDate.Date).TotalDays > MaxWeeks * 7) return $"A series cannot be longer than {MaxWeeks} weeks.";
        if (!Occurrences(day, firstDate, lastDate).Any()) return "The series has no meeting between these dates.";
        return null;
    }

    public static IEnumerable<DateTime> Occurrences(DayOfWeek day, DateTime firstDate, DateTime lastDate)
    {
        var date = firstDate.Date;
        while (date.DayOfWeek != day) date = date.AddDays(1);
        for (; date <= lastDate.Date; date = date.AddDays(7))
            yield return date;
    }
}
