using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Schedule.AddException;

public record AddExceptionCommand(Guid UserId, DateOnly Date, string Kind, string? Note)
    : IRequest<Result<ScheduleExceptionResponse>>;
