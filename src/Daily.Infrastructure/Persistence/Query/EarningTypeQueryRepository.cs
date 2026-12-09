using Dapper;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class EarningTypeQueryRepository(NpgsqlConnection connection, ILogger<EarningTypeQueryRepository> logger) : IEarningTypeQueryRepository
{
    public async Task<Result<EarningTypeResponse>> GetById(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.earning_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);
            var type = await connection.QuerySingleOrDefaultAsync<EarningTypeResponse>(command);

            if (type is null)
                return Error.Finance.TypeNotFound;

            return type;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive earning type {TypeId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving earning type {TypeId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving earning type {TypeId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<EarningTypeResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.earning_types
                               order by title
                               """;

            var command = new CommandDefinition(sql, cancellationToken: token);
            var types = await connection.QueryAsync<EarningTypeResponse>(command);

            return types.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive earning types");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving earning types");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving earning types");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<EarningType>> GetForUpdate(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select id, title
                               from main.earning_types
                               where id = @id
                               """;

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);
            var row = await connection.QuerySingleOrDefaultAsync<EarningTypeRow>(command);

            if (row is null)
                return Error.Finance.TypeNotFound;

            return EarningType.Create(row.Id, row.Title);
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to load earning type {TypeId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while loading earning type {TypeId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while loading earning type {TypeId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    private sealed class EarningTypeRow
    {
        public long Id { get; init; }
        public string Title { get; init; } = string.Empty;
    }
}
