using Daily.Application.CQRS.Queries.Tasks.GetTasks;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class TaskRepositoryTest(TestInfrastructureFixture fixture)
{
    [Fact]
    public async Task Add_Then_GetById_Returns_Task_With_Type_Title()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var typeTitle = TestData.Title();
        var taskTypeId = await CreateTaskTypeAsync(connection, typeTitle);

        var task = HomeTask.Create(taskTypeId, performer, performer, 3, 2, new DateOnly(2026, 12, 20), "wash dishes").Value!;

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        var added = await command.Add(task, CancellationToken.None);
        var received = await query.GetById(added.Value, CancellationToken.None);

        Assert.True(added.IsSuccess);
        Assert.True(received.IsSuccess);
        Assert.Equal(typeTitle, received.Value!.TaskTypeTitle);
        Assert.Equal(StatusType.New, received.Value.Status);
        Assert.Equal(performer, received.Value.PerformerId);
        Assert.Equal(new DateOnly(2026, 12, 20), received.Value.DueDate);
    }

    [Fact]
    public async Task GetList_Filters_By_Performer_And_Status()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        var first = HomeTask.Create(taskTypeId, performer, performer, 3, 2).Value!;
        var second = HomeTask.Create(taskTypeId, performer, performer, 3, 2).Value!;
        await command.Add(first, CancellationToken.None);
        var secondId = await command.Add(second, CancellationToken.None);

        var loaded = await query.GetForUpdate(secondId.Value, CancellationToken.None);
        Assert.True(loaded.IsSuccess, loaded.Error.Message);
        loaded.Value!.Start();
        var updated = await command.Update(loaded.Value, CancellationToken.None);
        Assert.True(updated.IsSuccess, updated.Error.Message);

        var filter = new TaskFilter(performer, null, [StatusType.InProgress], null, null, null, null, null, null, null, null, 1, 20);
        var inProgress = await query.GetList(filter, CancellationToken.None);

        Assert.True(inProgress.IsSuccess);
        Assert.Single(inProgress.Value!.Items);
        Assert.Equal(secondId.Value, inProgress.Value.Items[0].Id);
    }

    [Fact]
    public async Task GetList_Overdue_Returns_Only_Overdue()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        var overdue = HomeTask.Create(taskTypeId, performer, performer, 3, 2, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-2), "overdue").Value!;
        var upcoming = HomeTask.Create(taskTypeId, performer, performer, 3, 2, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2), "upcoming").Value!;
        await command.Add(overdue, CancellationToken.None);
        await command.Add(upcoming, CancellationToken.None);

        var filter = new TaskFilter(performer, null, null, null, null, null, true, null, null, null, null, 1, 20);
        var result = await query.GetList(filter, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!.Items);
        Assert.Equal("overdue", result.Value.Items[0].Description);
    }

    [Fact]
    public async Task GetList_Search_Finds_By_Description_And_Type_Title()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var marker = Guid.NewGuid().ToString("N")[..8];
        var taskTypeId = await CreateTaskTypeAsync(connection, $"Кухня {marker}");

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        await command.Add(HomeTask.Create(taskTypeId, performer, performer, 3, 2, null, "wipe table").Value!, CancellationToken.None);

        var byTitle = new TaskFilter(null, null, null, null, null, null, null, null, null, marker, null, 1, 20);
        var foundByTitle = await query.GetList(byTitle, CancellationToken.None);

        var byDescription = new TaskFilter(null, null, null, null, null, null, null, null, null, "wipe table", null, 1, 20);
        var foundByDescription = await query.GetList(byDescription, CancellationToken.None);

        Assert.True(foundByTitle.IsSuccess);
        Assert.Equal(taskTypeId, Assert.Single(foundByTitle.Value!.Items).TaskTypeId);
        Assert.NotEmpty(foundByDescription.Value!.Items);
    }

    [Fact]
    public async Task GetList_Pagination_Returns_Page_And_Total()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        for (var index = 0; index < 3; index++)
            await command.Add(HomeTask.Create(taskTypeId, performer, performer, 3, 2).Value!, CancellationToken.None);

        var firstPage = new TaskFilter(performer, null, null, null, null, null, null, null, null, null, null, 1, 2);
        var result = await query.GetList(firstPage, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Items.Count);
        Assert.Equal(3, result.Value.Total);
        Assert.Equal(1, result.Value.Page);
        Assert.Equal(2, result.Value.PageSize);
    }

    [Fact]
    public async Task GetList_Sort_By_Priority_Desc_Returns_Highest_First()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        await command.Add(HomeTask.Create(taskTypeId, performer, performer, 1, 2, null, "low").Value!, CancellationToken.None);
        await command.Add(HomeTask.Create(taskTypeId, performer, performer, 5, 2, null, "high").Value!, CancellationToken.None);

        var filter = new TaskFilter(performer, null, null, null, null, null, null, null, null, null, "priority:desc", 1, 20);
        var result = await query.GetList(filter, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("high", result.Value!.Items[0].Description);
    }

    [Fact]
    public async Task Update_Persists_Status_And_Completion()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        var task = HomeTask.Create(taskTypeId, performer, performer, 3, 2).Value!;
        var added = await command.Add(task, CancellationToken.None);

        var loaded = await query.GetForUpdate(added.Value, CancellationToken.None);
        Assert.True(loaded.IsSuccess, loaded.Error.Message);
        loaded.Value!.Start();
        var completeAt = DateTime.UtcNow.AddMinutes(-1);
        loaded.Value.Complete(performer, completeAt);
        var updated = await command.Update(loaded.Value, CancellationToken.None);
        var received = await query.GetById(added.Value, CancellationToken.None);

        Assert.True(updated.IsSuccess);
        Assert.Equal(StatusType.Complete, received.Value!.Status);
        Assert.Equal(performer, received.Value.CompletedBy);
        Assert.NotNull(received.Value.CompleteAt);
    }

    [Fact]
    public async Task Delete_Removes_Task()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var performer = await CreateUserAsync(connection);
        var taskTypeId = await CreateTaskTypeAsync(connection);

        var command = new TaskCommandRepository(connection, NullLogger<TaskCommandRepository>.Instance);
        var query = new TaskQueryRepository(connection, NullLogger<TaskQueryRepository>.Instance);

        var added = await command.Add(HomeTask.Create(taskTypeId, performer, performer, 3, 2).Value!, CancellationToken.None);
        var deleted = await command.Delete(added.Value, CancellationToken.None);
        var received = await query.GetById(added.Value, CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.False(received.IsSuccess);
        Assert.Equal(Error.Task.TaskNotFound, received.Error);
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
