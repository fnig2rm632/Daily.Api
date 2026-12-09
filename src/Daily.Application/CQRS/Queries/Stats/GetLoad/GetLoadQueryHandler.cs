using Daily.Application.CQRS.Responses.Stats;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Stats.GetLoad;

public class GetLoadQueryHandler(IStatsQueryRepository repository, ILogger<GetLoadQueryHandler> logger)
    : IRequestHandler<GetLoadQuery, Result<List<LoadResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<LoadResponse>>> Handle(GetLoadQuery request, CancellationToken token)
    {
        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var load = await repository.GetLoad(request.From, request.To, token);

        if (!load.IsSuccess)
            logger.LogWarning("Load stats not received: {0}", load.Error.Message);
        else
            logger.LogInformation("Load stats received: {0} users", load.Value!.Count);

        return load;
    }
}
