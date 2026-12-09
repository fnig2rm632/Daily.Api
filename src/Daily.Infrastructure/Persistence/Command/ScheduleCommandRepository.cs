using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class ScheduleCommandRepository(NpgsqlConnection connection, ILogger<ScheduleCommandRepository> logger) : IScheduleCommandRepository
{
    public async Task<Result> UpsertSchedule(UserSchedule schedule, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.user_schedules (user_id, start_date, weekend_day, job_day)
                               values (@userId::uuid, @startDate, @weekendDay, @jobDay)
                               on conflict (user_id, start_date) do update
                                   set weekend_day = excluded.weekend_day,
                                       job_day     = excluded.job_day
                               """;

            var parameters = new
            {
                userId = schedule.Id,
                startDate = schedule.StartDate,
                weekendDay = schedule.WeekendDay,
                jobDay = schedule.JobDay
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Database.NoCompleted;

            return Result.Success();
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Schedule references unknown user {UserId}", schedule.Id);

            return Error.User.UserNotFound;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to save schedule of user {UserId}", schedule.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while saving schedule of user {UserId}", schedule.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while saving schedule of user {UserId}", schedule.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<long>> AddException(ScheduleException scheduleException, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.schedule_exceptions (user_id, date, kind, note)
                               values (@userId::uuid, @date, @kind, @note)
                               returning id
                               """;

            var parameters = new
            {
                userId = scheduleException.UserId,
                date = scheduleException.Date,
                kind = ToStorageKind(scheduleException.Kind),
                note = scheduleException.Note
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(postgresException, "Exception for user {UserId} on {Date} already exists",
                scheduleException.UserId, scheduleException.Date);

            return Error.Schedule.ExceptionExists;
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Exception references unknown user {UserId}", scheduleException.UserId);

            return Error.User.UserNotFound;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to add exception for user {UserId}", scheduleException.UserId);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while adding exception for user {UserId}", scheduleException.UserId);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while adding exception for user {UserId}", scheduleException.UserId);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> DeleteException(Guid userId, DateOnly date, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.schedule_exceptions
                               where user_id = @userId::uuid
                                 and date = @date
                               """;

            var command = new CommandDefinition(sql, new { userId, date }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Schedule.ExceptionNotFound;

            return Result.Success();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to delete exception of user {UserId} on {Date}", userId, date);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while deleting exception of user {UserId} on {Date}", userId, date);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while deleting exception of user {UserId} on {Date}", userId, date);

            return Error.Database.InternalServer;
        }
    }

    private static string ToStorageKind(ExceptionKind kind) => kind switch
    {
        ExceptionKind.Work => "work",
        ExceptionKind.Off => "off",
        _ => "off"
    };
}
