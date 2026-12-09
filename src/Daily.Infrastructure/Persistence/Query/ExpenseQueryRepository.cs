using Dapper;
using Daily.Application.CQRS.Queries.Finance.GetExpenses;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class ExpenseQueryRepository(NpgsqlConnection connection, ILogger<ExpenseQueryRepository> logger) : IExpenseQueryRepository
{
    public async Task<Result<List<ExpenseResponse>>> GetList(ExpenseFilter filter, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select e.id,
                                      e.date              as "Date",
                                      e.expense_type_id   as "ExpenseTypeId",
                                      et.title            as "ExpenseTypeTitle",
                                      e.user_id           as "UserId",
                                      e.cost,
                                      e.description
                               from main.expense_logs e
                               join main.expense_types et on et.id = e.expense_type_id
                               where e.date between @from and @to
                                 and (@userId::uuid is null or e.user_id = @userId::uuid)
                                 and (@expenseTypeId::bigint is null or e.expense_type_id = @expenseTypeId::bigint)
                               order by e.date desc, e.id desc
                               """;

            var parameters = new
            {
                from = filter.From,
                to = filter.To,
                userId = filter.UserId,
                expenseTypeId = filter.ExpenseTypeId
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var expenses = await connection.QueryAsync<ExpenseResponse>(command);

            return expenses.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive expenses");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving expenses");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving expenses");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<SummaryResponse>> GetSummary(
        DateOnly from,
        DateOnly to,
        string groupBy,
        string kind,
        CancellationToken token)
    {
        try
        {
            var sql = (groupBy, kind) switch
            {
                ("user", "earning") => """
                                       select u.login as "Title",
                                              sum(e.cost) as "Amount",
                                              count(*) as "Count"
                                       from main.earning_logs e
                                       join main.users u on u.id = e.user_id
                                       where e.date between @from and @to
                                       group by u.login
                                       order by 2 desc
                                       """,
                ("category", "earning") => """
                                           select et.title as "Title",
                                                  sum(e.cost) as "Amount",
                                                  count(*) as "Count"
                                           from main.earning_logs e
                                           join main.earning_types et on et.id = e.earning_type_id
                                           where e.date between @from and @to
                                           group by et.title
                                           order by 2 desc
                                           """,
                ("user", "expense") => """
                                       select u.login as "Title",
                                              sum(e.cost) as "Amount",
                                              count(*) as "Count"
                                       from main.expense_logs e
                                       join main.users u on u.id = e.user_id
                                       where e.date between @from and @to
                                       group by u.login
                                       order by 2 desc
                                       """,
                _ => """
                     select et.title as "Title",
                            sum(e.cost) as "Amount",
                            count(*) as "Count"
                     from main.expense_logs e
                     join main.expense_types et on et.id = e.expense_type_id
                     where e.date between @from and @to
                     group by et.title
                     order by 2 desc
                     """
            };

            var command = new CommandDefinition(sql, new { from, to }, cancellationToken: token);

            var groups = (await connection.QueryAsync<SummaryGroupResponse>(command)).ToList();

            return SummaryResponse.Create(from, to, groups);
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to build summary from {From} to {To}", from, to);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while building summary from {From} to {To}", from, to);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while building summary from {From} to {To}", from, to);

            return Error.Database.InternalServer;
        }
    }
}
