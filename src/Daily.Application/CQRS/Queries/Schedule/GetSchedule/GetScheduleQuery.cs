using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Schedule.GetSchedule;

public record GetScheduleQuery(Guid UserId) : IRequest<Result<ScheduleResponse>>;
