using RoomBook.Core.Models;

namespace RoomBook.Core.Services;

public record WaitlistResult(bool Success, WaitlistEntry? Entry, string? Error)
{
    public static WaitlistResult Ok(WaitlistEntry entry) => new(true, entry, null);
    public static WaitlistResult Fail(string error) => new(false, null, error);
}
