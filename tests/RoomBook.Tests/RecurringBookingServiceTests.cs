using RoomBook.Core.Services;

namespace RoomBook.Tests;

public class RecurringBookingServiceTests
{
    private static readonly DateTime Now = new(2027, 1, 10, 7, 0, 0);
    private static readonly DateTime Sunday = new(2027, 1, 10);

    private readonly BookingService _bookings;
    private readonly RecurringBookingService _service;
    private readonly MemoryAudit _audit = new();

    public RecurringBookingServiceTests()
    {
        _bookings = new BookingService(new MemoryRooms(), new MemoryBookings(), () => Now);
        _service = new RecurringBookingService(_bookings, new MemorySeries(), _audit);
    }

    [Fact]
    public void Books_every_week_of_the_series()
    {
        var result = _service.Create("oak", "dana.levi", "Weekly sync", DayOfWeek.Monday,
            TimeSpan.FromHours(9), TimeSpan.FromHours(10), Sunday, Sunday.AddDays(27));

        Assert.True(result.Success);
        Assert.True(result.Booked.Count == 4);
        Assert.Empty(result.Skipped);
        Assert.Single(_service.SeriesOf("dana.levi"));
    }

    [Fact]
    public void Skips_a_week_in_which_the_room_is_taken()
    {
        _bookings.Book("oak", "yoav.katz", Sunday.AddDays(8).AddHours(9), Sunday.AddDays(8).AddHours(10), "Review");

        var result = _service.Create("oak", "dana.levi", "Weekly sync", DayOfWeek.Monday,
            TimeSpan.FromHours(9), TimeSpan.FromHours(10), Sunday, Sunday.AddDays(27));

        Assert.True(result.Success);
        Assert.True(result.Booked.Count == 3);
        Assert.Single(result.Skipped);
    }

    [Fact]
    public void Does_not_save_a_series_in_which_nothing_could_be_booked()
    {
        var result = _service.Create("oak", "dana.levi", "Too long", DayOfWeek.Monday,
            TimeSpan.FromHours(9), TimeSpan.FromHours(15), Sunday, Sunday.AddDays(27));

        Assert.False(result.Success);
        Assert.Empty(_service.SeriesOf("dana.levi"));
    }

    [Fact]
    public void Records_the_series_in_the_audit_log()
    {
        _service.Create("oak", "dana.levi", "Weekly sync", DayOfWeek.Monday,
            TimeSpan.FromHours(9), TimeSpan.FromHours(10), Sunday, Sunday.AddDays(13));

        Assert.Single(_audit.Entries);
    }
}
