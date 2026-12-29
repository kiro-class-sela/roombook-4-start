using RoomBook.Core.Rules;

namespace RoomBook.Tests;

public class RecurrenceRulesTests
{
    private static readonly DateTime Sunday = new(2027, 1, 10);

    [Fact]
    public void Lists_one_date_for_every_week()
    {
        var dates = RecurrenceRules.Occurrences(DayOfWeek.Tuesday, Sunday, Sunday.AddDays(20)).ToList();

        Assert.True(dates.Count == 3);
        Assert.All(dates, d => Assert.True(d.DayOfWeek == DayOfWeek.Tuesday));
    }

    [Fact]
    public void Rejects_a_series_on_the_weekend()
    {
        Assert.False(RecurrenceRules.Validate(DayOfWeek.Friday, Sunday, Sunday.AddDays(14)) is null);
    }

    [Fact]
    public void Rejects_a_series_longer_than_twelve_weeks()
    {
        Assert.False(RecurrenceRules.Validate(DayOfWeek.Monday, Sunday, Sunday.AddDays(13 * 7)) is null);
        Assert.True(RecurrenceRules.Validate(DayOfWeek.Monday, Sunday, Sunday.AddDays(12 * 7)) is null);
    }

    [Fact]
    public void Rejects_a_series_with_no_meeting_in_the_range()
    {
        Assert.False(RecurrenceRules.Validate(DayOfWeek.Thursday, Sunday, Sunday.AddDays(2)) is null);
    }
}
