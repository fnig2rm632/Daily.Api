using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Schedule.GetCalendar;

public record GetCalendarQuery(Guid UserId, DateOnly From, DateOnly To) : IRequest<Result<List<CalendarDayResponse>>>;
