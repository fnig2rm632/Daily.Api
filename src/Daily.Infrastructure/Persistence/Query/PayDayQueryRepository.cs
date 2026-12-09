using Dapper;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class PayDayQueryRepository(NpgsqlConnection connection, ILogger<PayDayQueryRepository> logger) : IPayDayQueryRepository
{
    public async Task<Result<List<PayDayResponse>>> GetList(Guid? userId, DateOnly from, DateOnly to, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select user_id as "UserId",
                                      date    as "Date",
                                      sum     as "Amount"
                               from main.pay_days
                               where date between @from and @to
                                 and (@userId::uuid is null or user_id = @userId::uuid)
                               order by date
                               """;

            var command = new CommandDefinition(sql, new { userId, from, to }, cancellationToken: token);
            var payDays = await connection.QueryAsync<PayDayResponse>(command);

            return payDays.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive pay days");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving pay days");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving pay days");

            return Error.Database.InternalServer;
        }
    }
}
