using System.Text;
using Dapper;
using Daily.Application.CQRS.Queries.Tasks.GetTasks;
using Daily.Application.CQRS.Responses.Common;
using Daily.Application.CQRS.Responses.Tasks;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class TaskQueryRepository(NpgsqlConnection connection, ILogger<TaskQueryRepository> logger) : ITaskQueryRepository
{
    private const string SelectColumns = """
                                         t.id,
                                         t.task_type_id      as "TaskTypeId",
                                         tt.title            as "TaskTypeTitle",
                                         t.status_id::int    as "Status",
                                         t.user_performer_id as "PerformerId",
                                         t.user_creator_id   as "CreatorId",
                                         t.due_date          as "DueDate",
                                         t.priority,
                                         t.complexity,
                                         t.description,
                                         t.created_at        as "CreatedAt",
                                         t.complete_at       as "CompleteAt",
                                         t.completed_by      as "CompletedBy"
                                         """;

    private static readonly Dictionary<string, string> SortableColumns = new()
    {
        ["dueDate"] = "t.due_date",
        ["priority"] = "t.priority",
        ["complexity"] = "t.complexity",
        ["status"] = "t.status_id",
        ["id"] = "t.id",
        ["taskType"] = "tt.title"
    };

    public async Task<Result<TaskResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            var sql = $"""
                       select {SelectColumns}
                       from main.tasks t
                       join main.task_types tt on tt.id = t.task_type_id
                       where t.id = @id
                       """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var task = await connection.QuerySingleOrDefaultAsync<TaskResponse>(command);

            if (task is null)
                return Error.Task.TaskNotFound;

            return task;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive task {TaskId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving task {TaskId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving task {TaskId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<PagedResponse<TaskResponse>>> GetList(TaskFilter filter, CancellationToken token)
    {
        try
        {
            var parameters = new DynamicParameters();
            var where = BuildWhere(filter, parameters);
            var order = BuildOrder(filter.Sort);

            parameters.Add("limit", filter.PageSize);
            parameters.Add("offset", (filter.Page - 1) * filter.PageSize);

            var countSql = $"""
                            select count(*)
                            from main.tasks t
                            join main.task_types tt on tt.id = t.task_type_id
                            {where}
                            """;

            var itemsSql = $"""
                            select {SelectColumns}
                            from main.tasks t
                            join main.task_types tt on tt.id = t.task_type_id
                            {where}
                            order by {order}
                            limit @limit offset @offset
                            """;

            var countCommand = new CommandDefinition(countSql, parameters, cancellationToken: token);
            var total = await connection.ExecuteScalarAsync<long>(countCommand);

            var itemsCommand = new CommandDefinition(itemsSql, parameters, cancellationToken: token);
            var items = await connection.QueryAsync<TaskResponse>(itemsCommand);

            return PagedResponse<TaskResponse>.From(items.ToList(), filter.Page, filter.PageSize, total);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive tasks");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving tasks");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving tasks");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<HomeTask>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id,
                                      task_type_id      as "TaskTypeId",
                                      status_id         as "StatusId",
                                      user_performer_id as "UserPerformerId",
                                      user_creator_id   as "UserCreatorId",
                                      due_date          as "DueDate",
                                      priority,
                                      complexity,
                                      description,
                                      created_at        as "CreatedAt",
                                      complete_at       as "CompleteAt",
                                      completed_by      as "CompletedBy"
                               from main.tasks
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<TaskRow>(command);

            if (row is null)
                return Error.Task.TaskNotFound;

            return HomeTask.Create(
                row.Id,
                row.TaskTypeId,
                (StatusType)row.StatusId,
                row.UserPerformerId,
                row.UserCreatorId,
                row.Priority,
                row.Complexity,
                row.DueDate,
                row.Description,
                row.CreatedAt,
                row.CompleteAt,
                row.CompletedBy);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load task {TaskId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading task {TaskId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading task {TaskId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private static string BuildWhere(TaskFilter filter, DynamicParameters parameters)
    {
        var where = new StringBuilder("where 1 = 1");

        if (filter.PerformerId is not null)
        {
            where.Append(" and t.user_performer_id = @performerId::uuid");
            parameters.Add("performerId", filter.PerformerId);
        }

        if (filter.CreatorId is not null)
        {
            where.Append(" and t.user_creator_id = @creatorId::uuid");
            parameters.Add("creatorId", filter.CreatorId);
        }

        if (filter.Statuses is { Length: > 0 })
        {
            where.Append(" and t.status_id = any(@statuses)");
            parameters.Add("statuses", filter.Statuses.Select(status => (short)status).ToArray());
        }

        if (filter.TaskTypeIds is { Length: > 0 })
        {
            where.Append(" and t.task_type_id = any(@taskTypeIds)");
            parameters.Add("taskTypeIds", filter.TaskTypeIds);
        }

        if (filter.DueFrom is not null)
        {
            where.Append(" and t.due_date >= @dueFrom");
            parameters.Add("dueFrom", filter.DueFrom);
        }

        if (filter.DueTo is not null)
        {
            where.Append(" and t.due_date <= @dueTo");
            parameters.Add("dueTo", filter.DueTo);
        }

        if (filter.Overdue == true)
            where.Append(" and t.due_date < current_date and t.complete_at is null");

        if (filter.Priorities is { Length: > 0 })
        {
            where.Append(" and t.priority = any(@priorities)");
            parameters.Add("priorities", filter.Priorities);
        }

        if (filter.Complexities is { Length: > 0 })
        {
            where.Append(" and t.complexity = any(@complexities)");
            parameters.Add("complexities", filter.Complexities);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            where.Append(" and (t.description ilike @search or tt.title ilike @search)");
            parameters.Add("search", $"%{filter.Search.Trim()}%");
        }

        return where.ToString();
    }

    private static string BuildOrder(string? sort)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(sort))
        {
            foreach (var token in sort.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var pieces = token.Split(':', StringSplitOptions.TrimEntries);
                var key = pieces[0];

                if (!SortableColumns.TryGetValue(key, out var column))
                    continue;

                var descending = pieces.Length > 1 && pieces[1].Equals("desc", StringComparison.OrdinalIgnoreCase);
                var direction = descending ? "desc" : "asc";
                var nulls = key == "dueDate" ? " nulls last" : string.Empty;

                parts.Add($"{column} {direction}{nulls}");
            }
        }

        if (parts.Count == 0)
            parts.Add("t.due_date asc nulls last");

        parts.Add("t.priority desc");
        parts.Add("t.id desc");

        return string.Join(", ", parts);
    }

    private sealed class TaskRow
    {
        public long Id { get; init; }
        public long TaskTypeId { get; init; }
        public short StatusId { get; init; }
        public Guid UserPerformerId { get; init; }
        public Guid UserCreatorId { get; init; }
        public DateOnly? DueDate { get; init; }
        public short Priority { get; init; }
        public short Complexity { get; init; }
        public string? Description { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? CompleteAt { get; init; }
        public Guid? CompletedBy { get; init; }
    }
}
