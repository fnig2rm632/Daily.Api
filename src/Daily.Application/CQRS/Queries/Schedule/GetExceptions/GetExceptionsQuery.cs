using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Schedule.GetExceptions;

public record GetExceptionsQuery(Guid UserId, DateOnly? From, DateOnly? To)
    : IRequest<Result<List<ScheduleExceptionResponse>>>;
