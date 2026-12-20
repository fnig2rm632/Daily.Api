using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetSummary;

public class GetFinanceSummaryQueryHandler(
    IExpenseQueryRepository repository,
    IEventCommandRepository eventCommandRepository,
    ILogger<GetFinanceSummaryQueryHandler> logger)
    : IRequestHandler<GetFinanceSummaryQuery, Result<SummaryResponse>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<SummaryResponse>> Handle(GetFinanceSummaryQuery request, CancellationToken token)
    {
        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var groupBy = request.GroupBy.ToLowerInvariant();

        if (groupBy is not ("category" or "user"))
        {
            logger.LogWarning("Summary rejected: unknown grouping {0}", request.GroupBy);

            return Error.Finance.InvalidGroupBy(request.GroupBy);
        }

        var kind = request.Kind.ToLowerInvariant();

        if (kind is not ("expense" or "earning"))
        {
            logger.LogWarning("Summary rejected: unknown kind {0}", request.Kind);

            return Error.Finance.InvalidKind(request.Kind);
        }

        if (kind == "expense")
            await eventCommandRepository.MaterializeDueExpenses(
                null,
                DateOnly.FromDateTime(DateTime.UtcNow),
                token);

        var summary = await repository.GetSummary(request.From, request.To, groupBy, kind, token);

        if (!summary.IsSuccess)
            logger.LogWarning("Summary not received: {0}", summary.Error.Message);
        else
            logger.LogInformation("Summary received: {0} groups", summary.Value!.Groups.Count);

        return summary;
    }
}
