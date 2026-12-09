using Daily.Application.CQRS.Responses.Tasks;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.CreateTask;

public record CreateTaskCommand(
    long TaskTypeId,
    Guid PerformerId,
    Guid CreatorId,
    short Priority,
    short Complexity,
    DateOnly? DueDate,
    string? Description) : IRequest<Result<TaskResponse>>;
