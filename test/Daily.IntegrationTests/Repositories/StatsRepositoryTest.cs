using Dapper;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class StatsRepositoryTest(TestInfrastructureFixture fixture)
{
    private static readonly DateOnly Date = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Load_Counts_Completed_And_Open_Tasks_Per_Performer()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);
        var stats = new StatsQueryRepository(connection, NullLogger<StatsQueryRepository>.Instance);

        var completed = HomeTask.Create(taskTypeId, userId, userId, 3, 4, Date, "done").Value!;
        var completedId = await command.Add(completed, CancellationToken.None);

        var loaded = await query.GetForUpdate(completedId.Value, CancellationToken.None);
        loaded.Value!.Start();
        loaded.Value.Complete(userId, DateTime.UtcNow);
        await command.Update(loaded.Value, CancellationToken.None);

        var open = HomeTask.Create(taskTypeId, userId, userId, 3, 2, Date.AddDays(1), "open").Value!;
        await command.Add(open, CancellationToken.None);

        var result = await stats.GetLoad(Date, Date.AddDays(2), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var row = result.Value!.Single(item => item.UserId == userId);
        Assert.Equal(1, row.CompletedCount);
        Assert.Equal(4, row.CompletedComplexity);
        Assert.Equal(1, row.OpenCount);
        Assert.Equal(2, row.OpenComplexity);
    }

    [Fact]
    public async Task Breakdown_By_Type_Groups_Tasks()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var title = TestData.Title("btype");
        var taskTypeId = await CreateTaskTypeAsync(connection, title);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var stats = new StatsQueryRepository(connection, NullLogger<StatsQueryRepository>.Instance);

        for (var index = 0; index < 2; index++)
            await command.Add(
                HomeTask.Create(taskTypeId, userId, userId, 3, 2, Date, "task").Value!,
                CancellationToken.None);

        var result = await stats.GetBreakdown(Date, Date, "type", CancellationToken.None);

        Assert.True(result.IsSuccess);
        var row = result.Value!.Single(item => item.Title == title);
        Assert.Equal(2, row.Count);
    }

    [Fact]
    public async Task Breakdown_By_Status_Groups_Tasks()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var stats = new StatsQueryRepository(connection, NullLogger<StatsQueryRepository>.Instance);

        await command.Add(HomeTask.Create(taskTypeId, userId, userId, 3, 2, Date, "one").Value!, CancellationToken.None);
        await command.Add(HomeTask.Create(taskTypeId, userId, userId, 3, 2, Date, "two").Value!, CancellationToken.None);

        var result = await stats.GetBreakdown(Date, Date, "status", CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value!, item => item.Title == "new" && item.Count >= 2);
    }

    private static async Task<Guid> CreateUserAsync(NpgsqlConnection connection)
    {
        var user = User.Create(TestData.Login(), "hashed").Value!;
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var added = await command.Add(user, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return user.Id;
    }

    private static async Task<long> CreateTaskTypeAsync(NpgsqlConnection connection, string? title = null)
    {
        var taskType = TaskType.Create(title ?? TestData.Title()).Value!;
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);
        var added = await command.Add(taskType, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return added.Value;
    }
}
