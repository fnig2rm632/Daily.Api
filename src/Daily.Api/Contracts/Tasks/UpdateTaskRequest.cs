namespace Daily.Api.Contracts.Tasks;

public record UpdateTaskRequest(
    long? TaskTypeId,
    DateOnly? DueDate,
    short? Priority,
    short? Complexity,
    string? Description);
