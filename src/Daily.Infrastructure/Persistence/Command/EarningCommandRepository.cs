using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class EarningCommandRepository(NpgsqlConnection connection, ILogger<EarningCommandRepository> logger) : IEarningCommandRepository
{
    public async Task<Result<long>> Add(EarningLog earning, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.earning_logs (date, earning_type_id, user_id, account_in_id, account_out_id, cost, description)
                               values (@date, @earningTypeId, @userId::uuid, @accountInId, @accountOutId, @cost, @description)
                               returning id
                               """;

            var parameters = new
            {
                date = earning.Date,
                earningTypeId = earning.EarningTypeId,
                userId = earning.UserId,
                accountInId = earning.AccountInId,
                accountOutId = earning.AccountOutId,
                cost = earning.Cost,
                description = earning.Description
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);
            var id = await connection.QuerySingleAsync<long>(command);

            return id;
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Earning references unknown type, user or account");

            return Error.Finance.TypeNotFound;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to create earning");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while creating earning");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while creating earning");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(long id, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.earning_logs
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
            logger.LogError(npgsqlException, "Failed to delete earning {EarningId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while deleting earning {EarningId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while deleting earning {EarningId}", id);

            return Error.Database.InternalServer;
        }
    }
}
