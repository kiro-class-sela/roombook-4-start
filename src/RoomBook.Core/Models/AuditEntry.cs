namespace RoomBook.Core.Models;

public record AuditEntry(DateTime At, string Person, string Action, string Details);
