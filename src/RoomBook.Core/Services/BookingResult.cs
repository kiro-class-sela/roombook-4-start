using RoomBook.Core.Models;

namespace RoomBook.Core.Services;

public record BookingResult(bool Success, Booking? Booking, string? Error)
{
    public static BookingResult Ok(Booking booking) => new(true, booking, null);
    public static BookingResult Fail(string error) => new(false, null, error);
}
