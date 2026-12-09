using Dapper;
using Daily.Application.CQRS.Responses.Stats;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class StatsQueryRepository(NpgsqlConnection connection, ILogger<StatsQueryRepository> logger) : IStatsQueryRepository
{
    public async Task<Result<List<LoadResponse>>> GetLoad(DateOnly from, DateOnly to, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select u.id                                                       as "UserId",
                                      u.login                                                    as "Login",
                                      count(t.id) filter (where t.complete_at is not null)        as "CompletedCount",
                                      coalesce(sum(t.complexity) filter (where t.complete_at is not null), 0) as "CompletedComplexity",
                                      count(t.id) filter (where t.complete_at is null)            as "OpenCount",
                                      coalesce(sum(t.complexity) filter (where t.complete_at is null), 0)     as "OpenComplexity"
                               from main.users u
                               left join main.tasks t
                                      on t.user_performer_id = u.id
                                     and ((t.complete_at is not null and t.complete_at::date between @from and @to)
                                          or (t.complete_at is null and t.due_date between @from and @to))
                               group by u.id, u.login
                               order by "CompletedCount" desc, u.login
                               """;

            var command = new CommandDefinition(sql, new { from, to }, cancellationToken: token);
            var rows = await connection.QueryAsync<LoadResponse>(command);

            return rows.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to build load stats from {From} to {To}", from, to);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while building load stats from {From} to {To}", from, to);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while building load stats from {From} to {To}", from, to);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<BreakdownResponse>>> GetBreakdown(DateOnly from, DateOnly to, string groupBy, CancellationToken token)
    {
        try
        {
            var sql = groupBy == "status"
                ? """
                  select st.title as "Title",
                         count(*)  as "Count"
                  from main.tasks t
                  join main.status_types st on st.id = t.status_id
                  where (t.complete_at is not null and t.complete_at::date between @from and @to)
                     or (t.complete_at is null and t.due_date between @from and @to)
                  group by st.title
                  order by 2 desc
                  """
                : """
                  select tt.title as "Title",
                         count(*)  as "Count"
                  from main.tasks t
                  join main.task_types tt on tt.id = t.task_type_id
                  where (t.complete_at is not null and t.complete_at::date between @from and @to)
                     or (t.complete_at is null and t.due_date between @from and @to)
                  group by tt.title
                  order by 2 desc
                  """;

            var command = new CommandDefinition(sql, new { from, to }, cancellationToken: token);
            var rows = await connection.QueryAsync<BreakdownResponse>(command);

            return rows.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to build task breakdown from {From} to {To}", from, to);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while building task breakdown from {From} to {To}", from, to);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while building task breakdown from {From} to {To}", from, to);

            return Error.Database.InternalServer;
        }
    }
}
