using Dapper;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class ExpenseTypeQueryRepository(NpgsqlConnection connection, ILogger<ExpenseTypeQueryRepository> logger) : IExpenseTypeQueryRepository
{
    public async Task<Result<ExpenseTypeResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.expense_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var type = await connection.QuerySingleOrDefaultAsync<ExpenseTypeResponse>(command);

            if (type is null)
                return Error.Finance.TypeNotFound;

            return type;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive expense type {TypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving expense type {TypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving expense type {TypeId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<ExpenseTypeResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.expense_types
                               order by title
                               """;

            var command = new CommandDefinition(sql, cancellationToken: token);

            var types = await connection.QueryAsync<ExpenseTypeResponse>(command);

            return types.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive expense types");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving expense types");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving expense types");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<ExpenseType>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.expense_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<ExpenseTypeRow>(command);

            if (row is null)
                return Error.Finance.TypeNotFound;

            return ExpenseType.Create(row.Id, row.Title);
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to load expense type {TypeId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while loading expense type {TypeId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while loading expense type {TypeId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class ExpenseTypeRow
    {
        public long Id { get; init; }
        public string Title { get; init; } = string.Empty;
    }
}
