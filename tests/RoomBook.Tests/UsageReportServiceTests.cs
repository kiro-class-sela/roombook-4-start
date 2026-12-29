using RoomBook.Core.Services;

namespace RoomBook.Tests;

public class UsageReportServiceTests
{
    private static readonly DateTime Now = new(2027, 1, 10, 7, 0, 0);
    private static readonly DateTime Day = new(2027, 1, 11);

    private readonly UsageReportService _report;

    public UsageReportServiceTests()
    {
        var rooms = new MemoryRooms();
        var bookings = new MemoryBookings();
        var service = new BookingService(rooms, bookings, () => Now);
        service.Book("oak", "dana.levi", Day.AddHours(9), Day.AddHours(11), "Planning");
        service.Book("oak", "dana.levi", Day.AddHours(14), Day.AddHours(15), "Review");
        service.Book("pine", "yoav.katz", Day.AddDays(1).AddHours(9), Day.AddDays(1).AddHours(10), "Sync");
        _report = new UsageReportService(rooms, bookings);
    }

    [Fact]
    public void Sums_the_booked_hours_of_every_room_in_the_range()
    {
        var oak = _report.Report(Day, Day).First(r => r.RoomId == "oak");

        Assert.True(oak.Bookings == 2);
        Assert.True(oak.BookedHours == 3.0);
        Assert.True(oak.Occupancy == 0.3);
    }

    [Fact]
    public void Leaves_out_bookings_outside_the_range()
    {
        Assert.True(_report.Report(Day, Day).First(r => r.RoomId == "pine").Bookings == 0);
        Assert.True(_report.Report(Day, Day.AddDays(1)).First(r => r.RoomId == "pine").Bookings == 1);
    }

    [Fact]
    public void Lists_the_busiest_room_first_and_includes_empty_rooms()
    {
        var rows = _report.Report(Day, Day.AddDays(1));

        Assert.True(rows[0].RoomId == "oak");
        Assert.True(rows.Count == 3);
    }
}
