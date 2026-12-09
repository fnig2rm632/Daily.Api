using Daily.Application.CQRS.Responses.Stats;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Stats.GetTaskBreakdown;

public class GetTaskBreakdownQueryHandler(IStatsQueryRepository repository, ILogger<GetTaskBreakdownQueryHandler> logger)
    : IRequestHandler<GetTaskBreakdownQuery, Result<List<BreakdownResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<BreakdownResponse>>> Handle(GetTaskBreakdownQuery request, CancellationToken token)
    {
        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var groupBy = request.GroupBy.ToLowerInvariant();

        if (groupBy is not ("status" or "type"))
            return Error.Stats.InvalidGroupBy(request.GroupBy);

        var breakdown = await repository.GetBreakdown(request.From, request.To, groupBy, token);

        if (!breakdown.IsSuccess)
            logger.LogWarning("Task breakdown not received: {0}", breakdown.Error.Message);

        return breakdown;
    }
}
