using Dapper;
using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class EventTypeQueryRepository(NpgsqlConnection connection, ILogger<EventTypeQueryRepository> logger) : IEventTypeQueryRepository
{
    public async Task<Result<EventTypeResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title, symbol
                               from main.event_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var eventType = await connection.QuerySingleOrDefaultAsync<EventTypeResponse>(command);

            if (eventType is null)
                return Error.EventType.EventTypeNotFound;

            return eventType;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive event type {EventTypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving event type {EventTypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving event type {EventTypeId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<EventTypeResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title, symbol
                               from main.event_types
                               order by title
                               """;

            var command = new CommandDefinition(sql, cancellationToken: token);

            var eventTypes = await connection.QueryAsync<EventTypeResponse>(command);

            return eventTypes.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive event types");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving event types");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving event types");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<EventType>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title, symbol
                               from main.event_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<EventTypeRow>(command);

            if (row is null)
                return Error.EventType.EventTypeNotFound;

            return EventType.Create(row.Id, row.Title, row.Symbol);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load event type {EventTypeId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading event type {EventTypeId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading event type {EventTypeId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class EventTypeRow
    {
        public long Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Symbol { get; init; } = string.Empty;
    }
}
