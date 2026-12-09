using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Schedule.GetCalendar;

public class GetCalendarQueryHandler(IScheduleQueryRepository repository, ILogger<GetCalendarQueryHandler> logger)
    : IRequestHandler<GetCalendarQuery, Result<List<CalendarDayResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<CalendarDayResponse>>> Handle(GetCalendarQuery request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty)
            return Error.User.EmptyId;

        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var calendar = await repository.GetCalendar(request.UserId, request.From, request.To, token);

        if (!calendar.IsSuccess)
            logger.LogWarning("Calendar of user {0} not received: {1}", request.UserId, calendar.Error.Message);
        else
            logger.LogInformation("Calendar of user {0} received: {1} days", request.UserId, calendar.Value!.Count);

        return calendar;
    }
}
