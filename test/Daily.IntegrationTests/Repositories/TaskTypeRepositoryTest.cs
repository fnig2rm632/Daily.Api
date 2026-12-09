using Dapper;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class TaskTypeRepositoryTest(TestInfrastructureFixture fixture)
{
    [Fact]
    public async Task Add_Returns_Generated_Id()
    {
        var title = TestData.Title();
        var taskType = TaskType.Create(title).Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);

        var added = await command.Add(taskType, CancellationToken.None);

        Assert.True(added.IsSuccess);
        Assert.True(added.Value > 0);
    }

    [Fact]
    public async Task Add_Duplicate_Title_Returns_Conflict()
    {
        var title = TestData.Title();
        var first = TaskType.Create(title).Value!;
        var second = TaskType.Create(title).Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);

        await command.Add(first, CancellationToken.None);
        var added = await command.Add(second, CancellationToken.None);

        Assert.False(added.IsSuccess);
        Assert.Equal(ErrorType.Conflict, added.Error.ErrorType);
        Assert.Equal(Error.TaskType.TitleExists, added.Error);
    }

    [Fact]
    public async Task Update_Changes_Title()
    {
        var taskType = TaskType.Create(TestData.Title()).Value!;
        var newTitle = TestData.Title("renamed");

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);
        var query = new TaskTypeQueryRepository(connection, NullLogger<TaskTypeQueryRepository>.Instance);

        var added = await command.Add(taskType, CancellationToken.None);
        var loaded = await query.GetForUpdate(added.Value, CancellationToken.None);
        loaded.Value!.ChangeTitle(newTitle);
        var updated = await command.Update(loaded.Value, CancellationToken.None);
        var received = await query.GetById(added.Value, CancellationToken.None);

        Assert.True(updated.IsSuccess);
        Assert.Equal(newTitle, received.Value!.Title);
    }

    [Fact]
    public async Task Delete_Unused_Removes_Row()
    {
        var taskType = TaskType.Create(TestData.Title()).Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);
        var query = new TaskTypeQueryRepository(connection, NullLogger<TaskTypeQueryRepository>.Instance);

        var added = await command.Add(taskType, CancellationToken.None);
        var deleted = await command.Delete(added.Value, CancellationToken.None);
        var received = await query.GetById(added.Value, CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.False(received.IsSuccess);
        Assert.Equal(ErrorType.NotFound, received.Error.ErrorType);
    }

    [Fact]
    public async Task Delete_Used_Returns_Conflict()
    {
        var taskType = TaskType.Create(TestData.Title()).Value!;
        var user = User.Create(TestData.Login(), "hashed").Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var userCommand = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var command = new TaskTypeCommandRepository(connection, NullLogger<TaskTypeCommandRepository>.Instance);

        var added = await command.Add(taskType, CancellationToken.None);
        await userCommand.Add(user, CancellationToken.None);

        await connection.ExecuteAsync(
            @"insert into tasks (task_type_id, status_id, user_performer_id, user_creator_id)
              values (@taskTypeId, 1, @userId::uuid, @userId::uuid)",
            new { taskTypeId = added.Value, userId = user.Id });

        var deleted = await command.Delete(added.Value, CancellationToken.None);

        Assert.False(deleted.IsSuccess);
        Assert.Equal(ErrorType.Conflict, deleted.Error.ErrorType);
        Assert.Equal(Error.TaskType.InUse, deleted.Error);
    }
}
