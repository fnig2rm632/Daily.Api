using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class HomeTask : Entity<long>
{
    private const int MinPriority = 1;
    private const int MaxPriority = 5;
    private const int MinComplexity = 1;
    private const int MaxComplexity = 5;
    private const int MaxDescriptionLength = 1000;

    public long TaskTypeId { get; private set; }
    public StatusType Status { get; private set; }
    public Guid UserPerformerId { get; private set; }
    public Guid UserCreatorId { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public short Priority { get; private set; }
    public short Complexity { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompleteAt { get; private set; }
    public Guid? CompletedBy { get; private set; }

    private HomeTask(
        long id,
        long taskTypeId,
        StatusType status,
        Guid userPerformerId,
        Guid userCreatorId,
        short priority,
        short complexity,
        DateOnly? dueDate,
        string? description,
        DateTime createdAt,
        DateTime? completeAt,
        Guid? completedBy) : base(id)
    {
        TaskTypeId = taskTypeId;
        Status = status;
        UserPerformerId = userPerformerId;
        UserCreatorId = userCreatorId;
        Priority = priority;
        Complexity = complexity;
        DueDate = dueDate;
        Description = description;
        CreatedAt = createdAt;
        CompleteAt = completeAt;
        CompletedBy = completedBy;
    }

    private HomeTask() { }

    public static Result<HomeTask> Create(
        long taskTypeId,
        Guid userPerformerId,
        Guid userCreatorId,
        short priority,
        short complexity,
        DateOnly? dueDate = null,
        string? description = null)
    {
        var validation = Validate(taskTypeId, userPerformerId, userCreatorId, priority, complexity, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new HomeTask(
            0,
            taskTypeId,
            StatusType.New,
            userPerformerId,
            userCreatorId,
            priority,
            complexity,
            dueDate,
            description,
            DateTime.UtcNow,
            null,
            null);
    }

    public static Result<HomeTask> Create(
        long id,
        long taskTypeId,
        StatusType status,
        Guid userPerformerId,
        Guid userCreatorId,
        short priority,
        short complexity,
        DateOnly? dueDate,
        string? description,
        DateTime createdAt,
        DateTime? completeAt,
        Guid? completedBy)
    {
        if (id <= 0)
            return Error.Task.EmptyId;

        var validation = Validate(taskTypeId, userPerformerId, userCreatorId, priority, complexity, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new HomeTask(
            id,
            taskTypeId,
            status,
            userPerformerId,
            userCreatorId,
            priority,
            complexity,
            dueDate,
            description,
            createdAt,
            completeAt,
            completedBy);
    }

    public Result Assign(Guid userPerformerId)
    {
        if (Status == StatusType.Complete)
            return Error.Task.AlreadyCompleted;

        if (userPerformerId == Guid.Empty)
            return Error.Task.EmptyPerformerId;

        UserPerformerId = userPerformerId;

        return Result.Success();
    }

    public Result Start()
    {
        if (Status != StatusType.New)
            return Error.Task.CannotStart;

        Status = StatusType.InProgress;

        return Result.Success();
    }

    public Result Complete(Guid completedBy, DateTime completeAt)
    {
        if (Status == StatusType.Complete)
            return Error.Task.AlreadyCompleted;

        if (Status != StatusType.InProgress)
            return Error.Task.CannotComplete;

        if (completedBy == Guid.Empty)
            return Error.Task.EmptyCompletedById;

        if (completeAt > DateTime.UtcNow)
            return Error.Task.CompletedAtInFuture;

        Status = StatusType.Complete;
        CompletedBy = completedBy;
        CompleteAt = completeAt;

        return Result.Success();
    }

    public Result Freeze()
    {
        if (Status == StatusType.Complete)
            return Error.Task.CannotFreeze;

        Status = StatusType.Frozen;

        return Result.Success();
    }

    public Result Unfreeze()
    {
        if (Status != StatusType.Frozen)
            return Error.Task.CannotUnfreeze;

        Status = StatusType.New;

        return Result.Success();
    }

    public Result ChangeTaskType(long taskTypeId)
    {
        if (taskTypeId <= 0)
            return Error.Task.EmptyTaskTypeId;

        if (Status == StatusType.Complete)
            return Error.Task.AlreadyCompleted;

        TaskTypeId = taskTypeId;

        return Result.Success();
    }

    public Result ChangePriority(short priority)
    {
        if (priority is < MinPriority or > MaxPriority)
            return Error.Task.PriorityOutOfRange;

        Priority = priority;

        return Result.Success();
    }

    public Result ChangeComplexity(short complexity)
    {
        if (complexity is < MinComplexity or > MaxComplexity)
            return Error.Task.ComplexityOutOfRange;

        Complexity = complexity;

        return Result.Success();
    }

    public Result Reschedule(DateOnly? dueDate)
    {
        if (Status == StatusType.Complete)
            return Error.Task.AlreadyCompleted;

        DueDate = dueDate;

        return Result.Success();
    }

    public Result ChangeDescription(string? description)
    {
        if (description is not null && description.Length > MaxDescriptionLength)
            return Error.Task.DescriptionTooLong(MaxDescriptionLength);

        Description = description;

        return Result.Success();
    }

    private static Result Validate(
        long taskTypeId,
        Guid userPerformerId,
        Guid userCreatorId,
        short priority,
        short complexity,
        string? description)
    {
        if (taskTypeId <= 0)
            return Error.Task.EmptyTaskTypeId;

        if (userPerformerId == Guid.Empty)
            return Error.Task.EmptyPerformerId;

        if (userCreatorId == Guid.Empty)
            return Error.Task.EmptyCreatorId;

        if (priority is < MinPriority or > MaxPriority)
            return Error.Task.PriorityOutOfRange;

        if (complexity is < MinComplexity or > MaxComplexity)
            return Error.Task.ComplexityOutOfRange;

        if (description is not null && description.Length > MaxDescriptionLength)
            return Error.Task.DescriptionTooLong(MaxDescriptionLength);

        return Result.Success();
    }
}
