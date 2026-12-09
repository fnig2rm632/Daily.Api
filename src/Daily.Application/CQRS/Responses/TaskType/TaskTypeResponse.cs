using TaskTypeEntity = Daily.Domain.Entities.TaskType;

namespace Daily.Application.CQRS.Responses.TaskType;

public class TaskTypeResponse
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;

    public static TaskTypeResponse From(TaskTypeEntity taskType)
    {
        return new TaskTypeResponse
        {
            Id = taskType.Id,
            Title = taskType.Title
        };
    }

    public static TaskTypeResponse From(long id, string title)
    {
        return new TaskTypeResponse
        {
            Id = id,
            Title = title
        };
    }
}
