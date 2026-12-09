using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.UpdateTask;

public record UpdateTaskCommand(
    long Id,
    long? TaskTypeId,
    DateOnly? DueDate,
    short? Priority,
    short? Complexity,
    string? Description) : IRequest<Result>;
