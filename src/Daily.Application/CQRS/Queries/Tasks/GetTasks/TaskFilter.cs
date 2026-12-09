using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Queries.Tasks.GetTasks;

public record TaskFilter(
    Guid? PerformerId,
    Guid? CreatorId,
    StatusType[]? Statuses,
    long[]? TaskTypeIds,
    DateOnly? DueFrom,
    DateOnly? DueTo,
    bool? Overdue,
    short[]? Priorities,
    short[]? Complexities,
    string? Search,
    string? Sort,
    int Page,
    int PageSize)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
}
