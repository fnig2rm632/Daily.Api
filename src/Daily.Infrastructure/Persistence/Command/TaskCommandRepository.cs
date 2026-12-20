using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class TaskCommandRepository(NpgsqlConnection connection, ILogger<TaskCommandRepository> logger) : ITaskCommandRepository
{
    public async Task<Result<long>> Add(HomeTask task, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.tasks (task_type_id,
                                                       status_id,
                                                       user_performer_id,
                                                       user_creator_id,
                                                       due_date,
                                                       priority,
                                                       complexity,
                                                       description,
                                                       created_at)
                               values (@taskTypeId,
                                       @statusId,
                                       @performerId::uuid,
                                       @creatorId::uuid,
                                       @dueDate,
                                       @priority,
                                       @complexity,
                                       @description,
                                       @createdAt)
                               returning id
                               """;

            var parameters = new DynamicParameters();
            parameters.Add("taskTypeId", task.TaskTypeId);
            parameters.Add("statusId", (short)task.Status);
            parameters.Add("performerId", task.UserPerformerId);
            parameters.Add("creatorId", task.UserCreatorId);
            parameters.Add("dueDate", task.DueDate);
            parameters.Add("priority", task.Priority);
            parameters.Add("complexity", task.Complexity);
            parameters.Add("description", task.Description);
            parameters.Add("createdAt", task.CreatedAt);

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Task references unknown task type or user");

            return Error.TaskType.TaskTypeNotFound;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to create task");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while creating task");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while creating task");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(HomeTask task, CancellationToken token)
    {
        try
        {
            const string sql = """
                               update main.tasks
                               set task_type_id      = @taskTypeId,
                                   status_id         = @statusId,
                                   user_performer_id = @performerId::uuid,
                                   user_creator_id   = @creatorId::uuid,
                                   due_date          = @dueDate,
                                   priority          = @priority,
                                   complexity        = @complexity,
                                   description       = @description,
                                   complete_at       = @completeAt,
                                   completed_by      = @completedBy
                               where id = @id
                               """;

            var parameters = new DynamicParameters();
            parameters.Add("id", task.Id);
            parameters.Add("taskTypeId", task.TaskTypeId);
            parameters.Add("statusId", (short)task.Status);
            parameters.Add("performerId", task.UserPerformerId);
            parameters.Add("creatorId", task.UserCreatorId);
            parameters.Add("dueDate", task.DueDate);
            parameters.Add("priority", task.Priority);
            parameters.Add("complexity", task.Complexity);
            parameters.Add("description", task.Description);
            parameters.Add("completeAt", task.CompleteAt);
            parameters.Add("completedBy", task.CompletedBy);

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Task.TaskNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(exception, "Task update references unknown task type or user");

            return Error.TaskType.TaskTypeNotFound;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to update task {TaskId}", task.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while updating task {TaskId}", task.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while updating task {TaskId}", task.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.tasks
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Task.TaskNotFound;

            return Result.Success();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to delete task {TaskId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while deleting task {TaskId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while deleting task {TaskId}", id);

            return Error.Database.InternalServer;
        }
    }
}
