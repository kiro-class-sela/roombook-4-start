namespace RoomBook.Api.Contracts;

public record RecurringSeriesRequest(string RoomId, string BookedBy, string Title, DayOfWeek Day,
    TimeSpan StartTime, TimeSpan EndTime, DateTime FirstDate, DateTime LastDate);

public record EquipmentAssignmentRequest(string EquipmentId, int Quantity, string ChangedBy);
