using Dapper;
using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class ScheduleQueryRepository(NpgsqlConnection connection, ILogger<ScheduleQueryRepository> logger) : IScheduleQueryRepository
{
    public async Task<Result<ScheduleResponse>> GetSchedule(Guid userId, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select user_id     as "UserId",
                                      start_date  as "StartDate",
                                      weekend_day as "WeekendDay",
                                      job_day     as "JobDay"
                               from main.user_schedules
                               where user_id = @userId::uuid
                               order by start_date desc
                               limit 1
                               """;

            var command = new CommandDefinition(sql, new { userId }, cancellationToken: token);

            var schedule = await connection.QuerySingleOrDefaultAsync<ScheduleResponse>(command);

            if (schedule is null)
                return Error.Schedule.ScheduleNotFound;

            return schedule;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive schedule of user {UserId}", userId);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving schedule of user {UserId}", userId);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving schedule of user {UserId}", userId);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<CalendarDayResponse>>> GetCalendar(Guid userId, DateOnly from, DateOnly to, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select d::date as "Date",
                                      main.is_day_off(@userId::uuid, d::date) as "DayOff",
                                      case
                                          when exists (select 1
                                                       from main.schedule_exceptions e
                                                       where e.user_id = @userId::uuid
                                                         and e.date = d::date)
                                              then 'exception'
                                          else 'cycle'
                                          end as "Source"
                               from generate_series(@from::date, @to::date, interval '1 day') as d
                               """;

            var parameters = new { userId, from, to };
            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var days = await connection.QueryAsync<CalendarDayResponse>(command);

            return days.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive calendar of user {UserId}", userId);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving calendar of user {UserId}", userId);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving calendar of user {UserId}", userId);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<ScheduleExceptionResponse>>> GetExceptions(Guid userId, DateOnly? from, DateOnly? to, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id,
                                      user_id as "UserId",
                                      date,
                                      kind,
                                      note
                               from main.schedule_exceptions
                               where user_id = @userId::uuid
                                 and (@from::date is null or date >= @from::date)
                                 and (@to::date is null or date <= @to::date)
                               order by date
                               """;

            var parameters = new { userId, from, to };
            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var exceptions = await connection.QueryAsync<ScheduleExceptionResponse>(command);

            return exceptions.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive exceptions of user {UserId}", userId);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving exceptions of user {UserId}", userId);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving exceptions of user {UserId}", userId);

            return Error.Database.InternalServer;
        }
    }
}
