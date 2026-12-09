namespace Daily.Api.Contracts.Tasks;

public record CreateTaskRequest(
    long TaskTypeId,
    Guid PerformerId,
    short Priority,
    short Complexity,
    DateOnly? DueDate,
    string? Description);
