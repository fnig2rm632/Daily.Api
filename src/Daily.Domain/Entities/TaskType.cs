using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class TaskType : Entity<long>
{
    private const int MaxTitleLength = 100;

    public string Title { get; private set; } = string.Empty;

    private TaskType(long id, string title) : base(id)
    {
        Title = title;
    }

    private TaskType() { }

    public static Result<TaskType> Create(string title)
    {
        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new TaskType(0, title);
    }

    public static Result<TaskType> Create(long id, string title)
    {
        if (id <= 0)
            return Error.TaskType.EmptyId;

        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new TaskType(id, title);
    }

    public Result ChangeTitle(string title)
    {
        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        Title = title;

        return Result.Success();
    }

    private static Result Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Error.TaskType.EmptyTitle;

        if (title.Length > MaxTitleLength)
            return Error.TaskType.TitleTooLong(MaxTitleLength);

        return Result.Success();
    }
}
