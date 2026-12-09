using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetPayDays;

public class GetPayDaysQueryHandler(IPayDayQueryRepository repository, ILogger<GetPayDaysQueryHandler> logger)
    : IRequestHandler<GetPayDaysQuery, Result<List<PayDayResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<PayDayResponse>>> Handle(GetPayDaysQuery request, CancellationToken token)
    {
        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var payDays = await repository.GetList(request.UserId, request.From, request.To, token);

        if (!payDays.IsSuccess)
            logger.LogWarning("Pay days not received: {0}", payDays.Error.Message);

        return payDays;
    }
}
