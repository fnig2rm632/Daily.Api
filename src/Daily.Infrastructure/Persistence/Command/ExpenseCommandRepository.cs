using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class ExpenseCommandRepository(NpgsqlConnection connection, ILogger<ExpenseCommandRepository> logger) : IExpenseCommandRepository
{
    public async Task<Result<long>> Add(ExpenseLog expense, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.expense_logs (date, expense_type_id, user_id, cost, description)
                               values (@date, @expenseTypeId, @userId::uuid, @cost, @description)
                               returning id
                               """;

            var parameters = new
            {
                date = expense.Date,
                expenseTypeId = expense.ExpenseTypeId,
                userId = expense.UserId,
                cost = expense.Cost,
                description = expense.Description
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Expense references unknown type or user");

            return Error.Finance.TypeNotFound;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to create expense");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while creating expense");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while creating expense");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.expense_logs
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Finance.EntryNotFound;

            return Result.Success();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to delete expense {ExpenseId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while deleting expense {ExpenseId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while deleting expense {ExpenseId}", id);

            return Error.Database.InternalServer;
        }
    }
}
