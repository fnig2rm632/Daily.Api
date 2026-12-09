using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetEarnings;

public class GetEarningsQueryHandler(IEarningQueryRepository repository, ILogger<GetEarningsQueryHandler> logger)
    : IRequestHandler<GetEarningsQuery, Result<List<EarningResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<EarningResponse>>> Handle(GetEarningsQuery request, CancellationToken token)
    {
        if (request.Filter.From > request.Filter.To)
            return Error.Common.InvalidDateRange;

        if (request.Filter.To.DayNumber - request.Filter.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var earnings = await repository.GetList(request.Filter, token);

        if (!earnings.IsSuccess)
            logger.LogWarning("Earnings not received: {0}", earnings.Error.Message);
        else
            logger.LogInformation("Earnings received: {0}", earnings.Value!.Count);

        return earnings;
    }
}
