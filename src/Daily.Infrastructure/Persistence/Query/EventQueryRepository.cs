using Dapper;
using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class EventQueryRepository(NpgsqlConnection connection, ILogger<EventQueryRepository> logger) : IEventQueryRepository
{
    private const string SelectColumns = """
                                         e.id,
                                         e.event_type_id    as "EventTypeId",
                                         et.title           as "EventTypeTitle",
                                         et.symbol          as "Symbol",
                                         e.user_id          as "UserId",
                                         e.title,
                                         e.start_date       as "StartDate",
                                         e.repeat_kind::int as "RepeatKind",
                                         e.repeat_interval  as "RepeatInterval",
                                         e.end_date         as "EndDate",
                                         e.note,
                                         e.amount,
                                         e.expense_type_id  as "ExpenseTypeId",
                                         ext.title          as "ExpenseTypeTitle"
                                         """;

    public async Task<Result<EventResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            var sql = $"""
                       select {SelectColumns}
                       from main.events e
                       join main.event_types et on et.id = e.event_type_id
                       left join main.expense_types ext on ext.id = e.expense_type_id
                       where e.id = @id
                       """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var found = await connection.QuerySingleOrDefaultAsync<EventResponse>(command);

            if (found is null)
                return Error.Event.EventNotFound;

            return found;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive event {EventId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving event {EventId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving event {EventId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<EventResponse>>> GetList(Guid userId, CancellationToken token)
    {
        try
        {
            var sql = $"""
                       select {SelectColumns}
                       from main.events e
                       join main.event_types et on et.id = e.event_type_id
                       left join main.expense_types ext on ext.id = e.expense_type_id
                       where e.user_id = @userId
                       order by e.start_date, e.id
                       """;

            var command = new CommandDefinition(sql, new { userId }, cancellationToken: token);

            var events = await connection.QueryAsync<EventResponse>(command);

            return events.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive events");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving events");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving events");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<EventOccurrenceResponse>>> GetOccurrences(Guid userId, DateOnly from, DateOnly to, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select e.id        as "EventId",
                                      d::date     as "Date",
                                      e.title,
                                      et.title    as "EventTypeTitle",
                                      et.symbol,
                                      e.amount
                               from main.events e
                               join main.event_types et on et.id = e.event_type_id
                               cross join lateral generate_series(@from::date, @to::date, interval '1 day') d
                               where e.user_id = @userId
                                 and d::date >= e.start_date
                                 and (e.end_date is null or d::date <= e.end_date)
                                 and (
                                       (e.repeat_kind = 0 and d::date = e.start_date)
                                    or (e.repeat_kind = 1 and (d::date - e.start_date) % (7 * e.repeat_interval) = 0)
                                    or (e.repeat_kind = 2
                                        and extract(day from d::date) = extract(day from e.start_date)
                                        and ((extract(year from d::date)::int - extract(year from e.start_date)::int) * 12
                                             + (extract(month from d::date)::int - extract(month from e.start_date)::int)) % e.repeat_interval = 0)
                                 )
                               order by d, e.id
                               """;

            var parameters = new { userId, from, to };
            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var occurrences = await connection.QueryAsync<EventOccurrenceResponse>(command);

            return occurrences.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive event occurrences");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving event occurrences");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving event occurrences");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<Event>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id,
                                      event_type_id    as "EventTypeId",
                                      user_id          as "UserId",
                                      title,
                                      start_date       as "StartDate",
                                      repeat_kind::int as "RepeatKind",
                                      repeat_interval  as "RepeatInterval",
                                      end_date         as "EndDate",
                                      note,
                                      amount,
                                      expense_type_id  as "ExpenseTypeId"
                               from main.events
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<EventRow>(command);

            if (row is null)
                return Error.Event.EventNotFound;

            return Event.Create(
                row.Id,
                row.EventTypeId,
                row.UserId,
                row.Title,
                row.StartDate,
                (EventRepeatKind)row.RepeatKind,
                row.RepeatInterval,
                row.EndDate,
                row.Note,
                row.Amount,
                row.ExpenseTypeId);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load event {EventId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading event {EventId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading event {EventId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class EventRow
    {
        public long Id { get; init; }
        public long EventTypeId { get; init; }
        public Guid UserId { get; init; }
        public string? Title { get; init; }
        public DateOnly StartDate { get; init; }
        public int RepeatKind { get; init; }
        public short RepeatInterval { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? Note { get; init; }
        public decimal? Amount { get; init; }
        public long? ExpenseTypeId { get; init; }
    }
}
