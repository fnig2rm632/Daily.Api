using Dapper;
using Daily.Application.CQRS.Responses.TaskType;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class TaskTypeQueryRepository(NpgsqlConnection connection, ILogger<TaskTypeQueryRepository> logger) : ITaskTypeQueryRepository
{
    public async Task<Result<TaskTypeResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, title
                                 from main.task_types
                                 where id = @id";

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var taskType = await connection.QuerySingleOrDefaultAsync<TaskTypeResponse>(command);

            if (taskType is null)
                return Error.TaskType.TaskTypeNotFound;

            return taskType;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive task type {TaskTypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving task type {TaskTypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving task type {TaskTypeId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<TaskTypeResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = @"select id, title
                                 from main.task_types
                                 order by title";

            var command = new CommandDefinition(sql, cancellationToken: token);

            var taskTypes = await connection.QueryAsync<TaskTypeResponse>(command);

            return taskTypes.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive task types");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving task types");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving task types");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<TaskType>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, title
                                 from main.task_types
                                 where id = @id";

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<TaskTypeRow>(command);

            if (row is null)
                return Error.TaskType.TaskTypeNotFound;

            return TaskType.Create(row.Id, row.Title);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load task type {TaskTypeId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading task type {TaskTypeId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading task type {TaskTypeId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class TaskTypeRow
    {
        public long Id { get; init; }
        public string Title { get; init; } = string.Empty;
    }
}
