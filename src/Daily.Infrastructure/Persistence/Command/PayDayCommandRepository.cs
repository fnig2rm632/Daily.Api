using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class PayDayCommandRepository(NpgsqlConnection connection, ILogger<PayDayCommandRepository> logger) : IPayDayCommandRepository
{
    public async Task<Result> Upsert(PayDay payDay, CancellationToken token)
    {
        try
        {
            const string sql = """
                               insert into main.pay_days (user_id, date, sum)
                               values (@userId::uuid, @date, @amount)
                               on conflict (user_id, date) do update
                                   set sum = excluded.sum
                               """;

            var parameters = new
            {
                userId = payDay.Id,
                date = payDay.Date,
                amount = payDay.Amount
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);
            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Database.NoCompleted;

            return Result.Success();
        }
        catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            logger.LogWarning(postgresException, "Pay day references unknown user {UserId}", payDay.Id);

            return Error.User.UserNotFound;
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to save pay day of user {UserId}", payDay.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while saving pay day of user {UserId}", payDay.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while saving pay day of user {UserId}", payDay.Id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Delete(Guid userId, DateOnly date, CancellationToken token)
    {
        try
        {
            const string sql = """
                               delete from main.pay_days
                               where user_id = @userId::uuid
                                 and date = @date
                               """;

            var command = new CommandDefinition(sql, new { userId, date }, cancellationToken: token);
            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Finance.PayDayNotFound;

            return Result.Success();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to delete pay day of user {UserId}", userId);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while deleting pay day of user {UserId}", userId);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while deleting pay day of user {UserId}", userId);

            return Error.Database.InternalServer;
        }
    }
}
