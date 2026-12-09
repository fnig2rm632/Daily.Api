
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Xunit;

namespace Daily.UnitTests.Domain;

public class HomeTaskTest
{
    private static readonly Guid PerformerId = Guid.NewGuid();
    private static readonly Guid CreatorId = Guid.NewGuid();
    private const long TaskTypeId = 1;

    [Fact]
    public void Create_Valid_Parameters_Creates_New_Task()
    {
        var result = HomeTask.Create(TaskTypeId, PerformerId, CreatorId, 3, 2, new DateOnly(2026, 12, 10), "wash dishes");

        Assert.True(result.IsSuccess);
        var task = result.Value;

        Assert.NotNull(task);
        Assert.Equal(0, task.Id);
        Assert.Equal(StatusType.New, task.Status);
        Assert.Equal(TaskTypeId, task.TaskTypeId);
        Assert.Equal(PerformerId, task.UserPerformerId);
        Assert.Equal(CreatorId, task.UserCreatorId);
        Assert.Equal("wash dishes", task.Description);
        Assert.Null(task.CompleteAt);
        Assert.Null(task.CompletedBy);
    }

    [Fact]
    public void Create_Empty_Performer_Returns_Validation_Error()
    {
        var result = HomeTask.Create(TaskTypeId, Guid.Empty, CreatorId, 3, 2);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error.ErrorType);
        Assert.Equal(Error.Task.EmptyPerformerId, result.Error);
    }

    [Fact]
    public void Create_Priority_Out_Of_Range_Returns_Validation_Error()
    {
        var result = HomeTask.Create(TaskTypeId, PerformerId, CreatorId, 7, 2);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Task.PriorityOutOfRange, result.Error);
    }

    [Fact]
    public void Start_From_New_Moves_To_In_Progress()
    {
        var task = CreateTask();

        var result = task.Start();

        Assert.True(result.IsSuccess);
        Assert.Equal(StatusType.InProgress, task.Status);
    }

    [Fact]
    public void Start_From_In_Progress_Returns_Business_Rule_Error()
    {
        var task = CreateTask();
        task.Start();

        var result = task.Start();

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.BusinessRule, result.Error.ErrorType);
        Assert.Equal(Error.Task.CannotStart, result.Error);
    }

    [Fact]
    public void Complete_From_In_Progress_Sets_Completion_Fields()
    {
        var task = CreateTask();
        task.Start();
        var completedAt = DateTime.UtcNow.AddMinutes(-1);

        var result = task.Complete(PerformerId, completedAt);

        Assert.True(result.IsSuccess);
        Assert.Equal(StatusType.Complete, task.Status);
        Assert.Equal(PerformerId, task.CompletedBy);
        Assert.Equal(completedAt, task.CompleteAt);
    }

    [Fact]
    public void Complete_From_New_Returns_Business_Rule_Error()
    {
        var task = CreateTask();

        var result = task.Complete(PerformerId, DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Task.CannotComplete, result.Error);
    }

    [Fact]
    public void Complete_In_Future_Returns_Validation_Error()
    {
        var task = CreateTask();
        task.Start();

        var result = task.Complete(PerformerId, DateTime.UtcNow.AddDays(1));

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Task.CompletedAtInFuture, result.Error);
    }

    [Fact]
    public void Complete_Already_Completed_Returns_Conflict_Error()
    {
        var task = CreateTask();
        task.Start();
        task.Complete(PerformerId, DateTime.UtcNow);

        var result = task.Complete(PerformerId, DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.Error.ErrorType);
        Assert.Equal(Error.Task.AlreadyCompleted, result.Error);
    }

    [Fact]
    public void Freeze_Completed_Returns_Business_Rule_Error()
    {
        var task = CreateTask();
        task.Start();
        task.Complete(PerformerId, DateTime.UtcNow);

        var result = task.Freeze();

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Task.CannotFreeze, result.Error);
    }

    [Fact]
    public void Unfreeze_Not_Frozen_Returns_Business_Rule_Error()
    {
        var task = CreateTask();

        var result = task.Unfreeze();

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.Task.CannotUnfreeze, result.Error);
    }

    private static HomeTask CreateTask()
    {
        var result = HomeTask.Create(TaskTypeId, PerformerId, CreatorId, 3, 2);
        return result.Value!;
    }
}
