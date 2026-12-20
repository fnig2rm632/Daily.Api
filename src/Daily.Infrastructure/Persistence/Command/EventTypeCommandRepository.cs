using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class EventTypeCommandRepository(NpgsqlConnection connection, ILogger<EventTypeCommandRepository> logger) : IEventTypeCommandRepository
{
    public async Task<Result<long>> Add(EventType eventType, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.event_types (title, symbol)
                               values (@Title, @Symbol)
                               returning id
                               """;

            var command = new CommandDefinition(sql, new { eventType.Title, eventType.Symbol }, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "Event type with title {Title} already exists", eventType.Title);

            return Error.EventType.TitleExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to create event type {Title}", eventType.Title);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while creating event type {Title}", eventType.Title);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while creating event type {Title}", eventType.Title);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(EventType eventType, CancellationToken token)
    {
        try
        {
            const string sql = """
                               update main.event_types
                               set title = @Title,
                                   symbol = @Symbol
                               where id = @Id
                               """;

            var command = new CommandDefinition(sql, new { eventType.Id, eventType.Title, eventType.Symbol }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.EventType.EventTypeNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "Event type title {Title} already exists", eventType.Title);

            return Error.EventType.TitleExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to update event type {EventTypeId}", eventType.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while updating event type {EventTypeId}", eventType.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while updating event type {EventTypeId}", eventType.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.event_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.EventType.EventTypeNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Event type {EventTypeId} is used by events", id);

            return Error.EventType.InUse;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to delete event type {EventTypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while deleting event type {EventTypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while deleting event type {EventTypeId}", id);

            return Error.Database.InternalServer;
        }
    }
}
