namespace RoomBook.Core.Models;

public record WaitlistEntry(Guid Id, string RoomId, string Person, DateTime Start, DateTime End, DateTime JoinedAt, DateTime? HeldUntil = null);
