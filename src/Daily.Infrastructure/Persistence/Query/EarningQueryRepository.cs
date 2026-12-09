using Dapper;
using Daily.Application.CQRS.Queries.Finance.GetEarnings;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class EarningQueryRepository(NpgsqlConnection connection, ILogger<EarningQueryRepository> logger) : IEarningQueryRepository
{
    public async Task<Result<List<EarningResponse>>> GetList(EarningFilter filter, CancellationToken token)
    {
        try
        {
            const string sql = """
                               select e.id,
                                      e.date             as "Date",
                                      e.earning_type_id  as "EarningTypeId",
                                      et.title           as "EarningTypeTitle",
                                      e.user_id          as "UserId",
                                      e.account_in_id    as "AccountInId",
                                      e.account_out_id   as "AccountOutId",
                                      e.cost,
                                      e.description
                               from main.earning_logs e
                               join main.earning_types et on et.id = e.earning_type_id
                               where e.date between @from and @to
                                 and (@userId::uuid is null or e.user_id = @userId::uuid)
                                 and (@earningTypeId::bigint is null or e.earning_type_id = @earningTypeId::bigint)
                               order by e.date desc, e.id desc
                               """;

            var parameters = new
            {
                from = filter.From,
                to = filter.To,
                userId = filter.UserId,
                earningTypeId = filter.EarningTypeId
            };

            var command = new CommandDefinition(sql, parameters, cancellationToken: token);
            var earnings = await connection.QueryAsync<EarningResponse>(command);

            return earnings.ToList();
        }
        catch (NpgsqlException npgsqlException)
        {
            logger.LogError(npgsqlException, "Failed to receive earnings");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException timeoutException)
        {
            logger.LogError(timeoutException, "Timeout while receiving earnings");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception unknownException)
        {
            logger.LogError(unknownException, "Unexpected error while receiving earnings");

            return Error.Database.InternalServer;
        }
    }
}
