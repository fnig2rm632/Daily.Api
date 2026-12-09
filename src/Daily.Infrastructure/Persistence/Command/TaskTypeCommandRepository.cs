using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class TaskTypeCommandRepository(NpgsqlConnection connection, ILogger<TaskTypeCommandRepository> logger) : ITaskTypeCommandRepository
{
    public async Task<Result<long>> Add(TaskType taskType, CancellationToken token)
    {
        try
        {
            const string sql = @"insert into main.task_types (title)
                                 values (@Title)
                                 returning id";

            var command = new CommandDefinition(sql, new { taskType.Title }, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "Task type with title {Title} already exists", taskType.Title);

            return Error.TaskType.TitleExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to create task type {Title}", taskType.Title);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while creating task type {Title}", taskType.Title);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while creating task type {Title}", taskType.Title);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(TaskType taskType, CancellationToken token)
    {
        try
        {
            const string sql = @"update main.task_types
                                 set title = @Title
                                 where id = @Id";

            var command = new CommandDefinition(sql, new { taskType.Id, taskType.Title }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.TaskType.TaskTypeNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "Task type with title {Title} already exists", taskType.Title);

            return Error.TaskType.TitleExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to update task type {TaskTypeId}", taskType.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while updating task type {TaskTypeId}", taskType.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while updating task type {TaskTypeId}", taskType.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string countSql = @"select count(*)
                                      from main.tasks
                                      where task_type_id = @id";

            var countCommand = new CommandDefinition(countSql, new { id }, cancellationToken: token);
            var tasks = await connection.ExecuteScalarAsync<long>(countCommand);

            if (tasks > 0)
                return Error.TaskType.InUse;

            const string deleteSql = @"delete from main.task_types
                                       where id = @id";

            var deleteCommand = new CommandDefinition(deleteSql, new { id }, cancellationToken: token);
            var result = await connection.ExecuteAsync(deleteCommand);

            if (result == 0)
                return Error.TaskType.TaskTypeNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Task type {TaskTypeId} is used by tasks", id);

            return Error.TaskType.InUse;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to delete task type {TaskTypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while deleting task type {TaskTypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while deleting task type {TaskTypeId}", id);

            return Error.Database.InternalServer;
        }
    }
}
