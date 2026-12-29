namespace RoomBook.Core.Models;

/// <summary>A weekly meeting: the same room, day and time, between two dates.</summary>
public record RecurringSeries(Guid Id, string RoomId, string BookedBy, string Title, DayOfWeek Day,
    TimeSpan StartTime, TimeSpan EndTime, DateTime FirstDate, DateTime LastDate);
