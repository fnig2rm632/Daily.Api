using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class EventCommandRepository(NpgsqlConnection connection, ILogger<EventCommandRepository> logger) : IEventCommandRepository
{
    public async Task<Result<long>> Add(Event eventModel, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.events (event_type_id,
                                                        user_id,
                                                        title,
                                                        start_date,
                                                        repeat_kind,
                                                        repeat_interval,
                                                        end_date,
                                                        note,
                                                        amount,
                                                        expense_type_id)
                               values (@eventTypeId,
                                       @userId::uuid,
                                       @title,
                                       @startDate,
                                       @repeatKind,
                                       @repeatInterval,
                                       @endDate,
                                       @note,
                                       @amount,
                                       @expenseTypeId)
                               returning id
                               """;

            var parameters = new DynamicParameters();
            parameters.Add("eventTypeId", eventModel.EventTypeId);
            parameters.Add("userId", eventModel.UserId);
            parameters.Add("title", eventModel.Title);
            parameters.Add("startDate", eventModel.StartDate);
            parameters.Add("repeatKind", (short)eventModel.RepeatKind);
            parameters.Add("repeatInterval", eventModel.RepeatInterval);
            parameters.Add("endDate", eventModel.EndDate);
            parameters.Add("note", eventModel.Note);
            parameters.Add("amount", eventModel.Amount);
            parameters.Add("expenseTypeId", eventModel.ExpenseTypeId);

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Event references unknown event type, user or expense type");

            return Error.EventType.EventTypeNotFound;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to create event");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while creating event");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while creating event");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(Event eventModel, CancellationToken token)
    {
        try
        {
            const string sql = """
                               update main.events
                               set event_type_id   = @eventTypeId,
                                   title           = @title,
                                   start_date      = @startDate,
                                   repeat_kind     = @repeatKind,
                                   repeat_interval = @repeatInterval,
                                   end_date        = @endDate,
                                   note            = @note,
                                   amount          = @amount,
                                   expense_type_id = @expenseTypeId
                               where id = @id
                               """;

            var parameters = new DynamicParameters();
            parameters.Add("id", eventModel.Id);
            parameters.Add("eventTypeId", eventModel.EventTypeId);
            parameters.Add("title", eventModel.Title);
            parameters.Add("startDate", eventModel.StartDate);
            parameters.Add("repeatKind", (short)eventModel.RepeatKind);
            parameters.Add("repeatInterval", eventModel.RepeatInterval);
            parameters.Add("endDate", eventModel.EndDate);
            parameters.Add("note", eventModel.Note);
            parameters.Add("amount", eventModel.Amount);
            parameters.Add("expenseTypeId", eventModel.ExpenseTypeId);

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Event.EventNotFound;

            const string cleanupSql = "delete from main.expense_logs where event_id = @id";

            await connection.ExecuteAsync(new CommandDefinition(cleanupSql, new { id = eventModel.Id }, cancellationToken: token));

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Event update references unknown event type or expense type");

            return Error.EventType.EventTypeNotFound;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to update event {EventId}", eventModel.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while updating event {EventId}", eventModel.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while updating event {EventId}", eventModel.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string sql = "delete from main.events where id = @id";

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Event.EventNotFound;

            return Result.Success();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to delete event {EventId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while deleting event {EventId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while deleting event {EventId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> MaterializeDueExpenses(Guid? userId, DateOnly today, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.expense_logs (date, expense_type_id, user_id, cost, description, event_id, event_date)
                               select d::date,
                                      e.expense_type_id,
                                      e.user_id,
                                      e.amount,
                                      coalesce(e.title, et.title),
                                      e.id,
                                      d::date
                               from main.events e
                               join main.event_types et on et.id = e.event_type_id
                               cross join lateral generate_series(
                                   e.start_date,
                                   least(coalesce(e.end_date, @today::date), @today::date),
                                   interval '1 day'
                               ) d
                               where e.amount is not null
                                 and e.expense_type_id is not null
                                 and e.start_date <= least(coalesce(e.end_date, @today::date), @today::date)
                                 and (@userId::uuid is null or e.user_id = @userId::uuid)
                                 and (
                                       (e.repeat_kind = 0 and d::date = e.start_date)
                                    or (e.repeat_kind = 1 and (d::date - e.start_date) % (7 * e.repeat_interval) = 0)
                                    or (e.repeat_kind = 2
                                        and extract(day from d::date) = extract(day from e.start_date)
                                        and ((extract(year from d::date)::int - extract(year from e.start_date)::int) * 12
                                             + (extract(month from d::date)::int - extract(month from e.start_date)::int)) % e.repeat_interval = 0)
                                 )
                               on conflict (event_id, event_date) where event_id is not null do nothing
                               """;

            var command = new CommandDefinition(sql, new { userId, today }, cancellationToken: token);

            await connection.ExecuteAsync(command);

            return Result.Success();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to materialize event expenses");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while materializing event expenses");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while materializing event expenses");

            return Error.Database.InternalServer;
        }
    }
}
