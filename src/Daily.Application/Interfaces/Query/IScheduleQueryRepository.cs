using Daily.Application.CQRS.Responses.Schedule;
using Daily.Domain.Common;

namespace Daily.Application.Interfaces.Query;

public interface IScheduleQueryRepository
{
    Task<Result<ScheduleResponse>> GetSchedule(Guid userId, CancellationToken token);
    Task<Result<List<CalendarDayResponse>>> GetCalendar(Guid userId, DateOnly from, DateOnly to, CancellationToken token);
    Task<Result<List<ScheduleExceptionResponse>>> GetExceptions(Guid userId, DateOnly? from, DateOnly? to, CancellationToken token);
}
