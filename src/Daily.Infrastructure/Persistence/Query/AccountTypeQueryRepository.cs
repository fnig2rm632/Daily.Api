using Dapper;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class AccountTypeQueryRepository(NpgsqlConnection connection, ILogger<AccountTypeQueryRepository> logger) : IAccountTypeQueryRepository
{
    public async Task<Result<AccountTypeResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.account_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);
            var type = await connection.QuerySingleOrDefaultAsync<AccountTypeResponse>(command);

            if (type is null)
                return Error.Finance.TypeNotFound;

            return type;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive account type {TypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving account type {TypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving account type {TypeId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<AccountTypeResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.account_types
                               order by title
                               """;

            var command = new CommandDefinition(sql, cancellationToken: token);
            var types = await connection.QueryAsync<AccountTypeResponse>(command);

            return types.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive account types");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving account types");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving account types");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<AccountType>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.account_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);
            var row = await connection.QuerySingleOrDefaultAsync<AccountTypeRow>(command);

            if (row is null)
                return Error.Finance.TypeNotFound;

            return AccountType.Create(row.Id, row.Title);
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to load account type {TypeId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while loading account type {TypeId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while loading account type {TypeId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class AccountTypeRow
    {
        public long Id { get; init; }
        public string Title { get; init; } = string.Empty;
    }
}
