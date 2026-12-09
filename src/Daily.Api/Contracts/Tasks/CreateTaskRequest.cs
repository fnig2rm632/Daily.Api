namespace Daily.Api.Contracts.Tasks;

public record CreateTaskRequest(
    long TaskTypeId,
    Guid PerformerId,
    Guid CreatorId,
    short Priority,
    short Complexity,
    DateOnly? DueDate,
    string? Description);
