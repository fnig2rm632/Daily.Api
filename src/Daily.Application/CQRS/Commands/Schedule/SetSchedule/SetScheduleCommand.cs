using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Schedule.SetSchedule;

public record SetScheduleCommand(Guid UserId, DateOnly StartDate, short WeekendDay, short JobDay)
    : IRequest<Result<ScheduleResponse>>;
