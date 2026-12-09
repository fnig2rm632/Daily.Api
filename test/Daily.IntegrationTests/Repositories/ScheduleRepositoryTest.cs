using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class ScheduleRepositoryTest(TestInfrastructureFixture fixture)
{
    private static readonly DateOnly StartDate = new(2026, 12, 1);

    [Fact]
    public async Task Upsert_Then_Get_Returns_Cycle()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        var schedule = UserSchedule.Create(userId, StartDate, 2, 2).Value!;
        var saved = await command.UpsertSchedule(schedule, CancellationToken.None);
        var received = await query.GetSchedule(userId, CancellationToken.None);

        Assert.True(saved.IsSuccess);
        Assert.True(received.IsSuccess);
        Assert.Equal(StartDate, received.Value!.StartDate);
        Assert.Equal(2, received.Value.WeekendDay);
        Assert.Equal(2, received.Value.JobDay);
    }

    [Fact]
    public async Task Upsert_Same_Start_Date_Updates_Cycle()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        await command.UpsertSchedule(UserSchedule.Create(userId, StartDate, 2, 2).Value!, CancellationToken.None);
        await command.UpsertSchedule(UserSchedule.Create(userId, StartDate, 1, 5).Value!, CancellationToken.None);

        var received = await query.GetSchedule(userId, CancellationToken.None);

        Assert.Equal(1, received.Value!.WeekendDay);
        Assert.Equal(5, received.Value.JobDay);
    }

    [Fact]
    public async Task GetSchedule_Unknown_User_Returns_NotFound()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        var received = await query.GetSchedule(Guid.NewGuid(), CancellationToken.None);

        Assert.False(received.IsSuccess);
        Assert.Equal(Error.Schedule.ScheduleNotFound, received.Error);
    }

    [Theory]
    [InlineData((short)2, (short)2)]
    [InlineData((short)2, (short)5)]
    [InlineData((short)3, (short)1)]
    public async Task Calendar_Matches_Domain_For_60_Days(short weekendDay, short jobDay)
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        var schedule = UserSchedule.Create(userId, StartDate, weekendDay, jobDay).Value!;
        await command.UpsertSchedule(schedule, CancellationToken.None);

        var to = StartDate.AddDays(59);
        var calendar = await query.GetCalendar(userId, StartDate, to, CancellationToken.None);

        Assert.True(calendar.IsSuccess);
        Assert.Equal(60, calendar.Value!.Count);

        foreach (var day in calendar.Value)
        {
            var expected = schedule.IsDayOff(day.Date);
            Assert.True(expected == day.DayOff, $"Date {day.Date}: expected {expected}, database says {day.DayOff}");
            Assert.Equal("cycle", day.Source);
        }
    }

    [Fact]
    public async Task Calendar_Marks_Exception_Source_And_Overrides_Cycle()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        await command.UpsertSchedule(UserSchedule.Create(userId, StartDate, 2, 2).Value!, CancellationToken.None);

        var offDay = StartDate.AddDays(2);
        var workDay = StartDate;

        await command.AddException(ScheduleException.Create(userId, offDay, ExceptionKind.Work).Value!, CancellationToken.None);
        await command.AddException(ScheduleException.Create(userId, workDay, ExceptionKind.Off).Value!, CancellationToken.None);

        var calendar = await query.GetCalendar(userId, StartDate, StartDate.AddDays(4), CancellationToken.None);

        var days = calendar.Value!;
        var overridden = days.Single(day => day.Date == offDay);
        var offOnWorkDay = days.Single(day => day.Date == workDay);

        Assert.False(overridden.DayOff);
        Assert.Equal("exception", overridden.Source);
        Assert.True(offOnWorkDay.DayOff);
        Assert.Equal("exception", offOnWorkDay.Source);
        Assert.Equal("cycle", days.Single(day => day.Date == StartDate.AddDays(3)).Source);
    }

    [Fact]
    public async Task AddException_Duplicate_Returns_Conflict()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var date = StartDate.AddDays(1);

        await command.AddException(ScheduleException.Create(userId, date, ExceptionKind.Off).Value!, CancellationToken.None);
        var second = await command.AddException(ScheduleException.Create(userId, date, ExceptionKind.Work).Value!, CancellationToken.None);

        Assert.False(second.IsSuccess);
        Assert.Equal(ErrorType.Conflict, second.Error.ErrorType);
        Assert.Equal(Error.Schedule.ExceptionExists, second.Error);
    }

    [Fact]
    public async Task DeleteException_Removes_Row()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var date = StartDate.AddDays(3);

        await command.AddException(ScheduleException.Create(userId, date, ExceptionKind.Work).Value!, CancellationToken.None);
        var deleted = await command.DeleteException(userId, date, CancellationToken.None);
        var secondDelete = await command.DeleteException(userId, date, CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.False(secondDelete.IsSuccess);
        Assert.Equal(Error.Schedule.ExceptionNotFound, secondDelete.Error);
    }

    [Fact]
    public async Task GetExceptions_Filters_By_Range()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new ScheduleCommandRepository(connection, NullLogger<ScheduleCommandRepository>.Instance);
        var query = new ScheduleQueryRepository(connection, NullLogger<ScheduleQueryRepository>.Instance);

        await command.AddException(ScheduleException.Create(userId, StartDate.AddDays(1), ExceptionKind.Work).Value!, CancellationToken.None);
        await command.AddException(ScheduleException.Create(userId, StartDate.AddDays(10), ExceptionKind.Off).Value!, CancellationToken.None);

        var range = await query.GetExceptions(userId, StartDate, StartDate.AddDays(5), CancellationToken.None);

        Assert.True(range.IsSuccess);
        var only = Assert.Single(range.Value!);
        Assert.Equal(StartDate.AddDays(1), only.Date);
        Assert.Equal("work", only.Kind);
    }

    private static async Task<Guid> CreateUserAsync(NpgsqlConnection connection)
    {
        var user = User.Create(TestData.Login(), "hashed").Value!;
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var added = await command.Add(user, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return user.Id;
    }
}
