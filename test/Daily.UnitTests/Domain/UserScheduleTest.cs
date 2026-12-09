
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Xunit;

namespace Daily.UnitTests.Domain;

public class UserScheduleTest
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly DateOnly StartDate = new(2026, 12, 1);

    [Fact]
    public void Create_Valid_Returns_Success()
    {
        var result = UserSchedule.Create(UserId, StartDate, 2, 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(UserId, result.Value!.Id);
        Assert.Equal(StartDate, result.Value.StartDate);
    }

    [Fact]
    public void Create_Zero_Weekend_Returns_Validation_Error()
    {
        var result = UserSchedule.Create(UserId, StartDate, 0, 2);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Schedule.WeekendTooShort, result.Error);
    }

    [Fact]
    public void Create_Negative_Job_Day_Returns_Validation_Error()
    {
        var result = UserSchedule.Create(UserId, StartDate, 2, -1);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Schedule.JobDayNegative, result.Error);
    }

    [Fact]
    public void Create_Empty_User_Returns_Validation_Error()
    {
        var result = UserSchedule.Create(Guid.Empty, StartDate, 2, 2);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error.ErrorType);
    }

    [Fact]
    public void IsDayOff_Two_By_Two_Cycle_Returns_Expected_Pattern()
    {
        var schedule = UserSchedule.Create(UserId, StartDate, 2, 2).Value!;

        var expected = new[]
        {
            (1, false), (2, false), (3, true), (4, true),
            (5, false), (6, false), (7, true), (8, true),
            (9, false), (10, false)
        };

        foreach (var (day, isDayOff) in expected)
            Assert.Equal(isDayOff, schedule.IsDayOff(StartDate.AddDays(day - 1)));
    }

    [Fact]
    public void IsDayOff_Before_Start_Date_Returns_False()
    {
        var schedule = UserSchedule.Create(UserId, StartDate, 2, 2).Value!;

        Assert.False(schedule.IsDayOff(StartDate.AddDays(-1)));
    }

    [Fact]
    public void IsDayOff_Five_Two_Cycle_Returns_Weekend_Only()
    {
        var monday = new DateOnly(2026, 12, 7);
        var schedule = UserSchedule.Create(UserId, monday, 2, 5).Value!;

        Assert.False(schedule.IsDayOff(monday));
        Assert.False(schedule.IsDayOff(monday.AddDays(4)));
        Assert.True(schedule.IsDayOff(monday.AddDays(5)));
        Assert.True(schedule.IsDayOff(monday.AddDays(6)));
        Assert.False(schedule.IsDayOff(monday.AddDays(7)));
    }

    [Fact]
    public void Reschedule_Changes_Cycle()
    {
        var schedule = UserSchedule.Create(UserId, StartDate, 2, 2).Value!;
        var newStart = StartDate.AddDays(3);

        var result = schedule.Reschedule(newStart, 1, 3);

        Assert.True(result.IsSuccess);
        Assert.Equal(newStart, schedule.StartDate);
        Assert.Equal(1, schedule.WeekendDay);
        Assert.Equal(3, schedule.JobDay);
        Assert.False(schedule.IsDayOff(newStart));
        Assert.True(schedule.IsDayOff(newStart.AddDays(3)));
    }
}
