namespace RoomBook.Core.Models;

public record Booking(Guid Id, string RoomId, string BookedBy, DateTime Start, DateTime End, string Title)
{
    public bool Overlaps(DateTime start, DateTime end) => Start < end && start < End;
}
