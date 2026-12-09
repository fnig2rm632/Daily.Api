using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class ExpenseTypeCommandRepository(NpgsqlConnection connection, ILogger<ExpenseTypeCommandRepository> logger) : IExpenseTypeCommandRepository
{
    public async Task<Result<long>> Add(ExpenseType type, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.expense_types (title)
                               values (@title)
                               returning id
                               """;

            var command = new CommandDefinition(sql, new { title = type.Title }, cancellationToken: token);

            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(postgresException, "Expense type with title {Title} already exists", type.Title);

            return Error.Finance.TitleExists;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to create expense type {Title}", type.Title);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while creating expense type {Title}", type.Title);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while creating expense type {Title}", type.Title);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(ExpenseType type, CancellationToken token)
    {
        try
        {
            const string sql = """
                               update main.expense_types
                               set title = @title
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id = type.Id, title = type.Title }, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Finance.TypeNotFound;

            return Result.Success();
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(postgresException, "Expense type with title {Title} already exists", type.Title);

            return Error.Finance.TitleExists;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to update expense type {TypeId}", type.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while updating expense type {TypeId}", type.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while updating expense type {TypeId}", type.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string countSql = """
                                    select count(*)
                                    from main.expense_logs
                                    where expense_type_id = @id
                                    """;

            var countCommand = new CommandDefinition(countSql, new { id }, cancellationToken: token);
            var used = await connection.ExecuteScalarAsync<long>(countCommand);

            if (used > 0)
                return Error.Finance.InUse;

            const string deleteSql = """
                                     delete from main.expense_types
                                     where id = @id
                                     """;

            var deleteCommand = new CommandDefinition(deleteSql, new { id }, cancellationToken: token);
            var result = await connection.ExecuteAsync(deleteCommand);

            if (result == 0)
                return Error.Finance.TypeNotFound;

            return Result.Success();
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Expense type {TypeId} is used by entries", id);

            return Error.Finance.InUse;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to delete expense type {TypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while deleting expense type {TypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while deleting expense type {TypeId}", id);

            return Error.Database.InternalServer;
        }
    }
}
