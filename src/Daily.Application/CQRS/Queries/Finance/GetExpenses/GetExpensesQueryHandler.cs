using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenses;

public class GetExpensesQueryHandler(IExpenseQueryRepository repository, ILogger<GetExpensesQueryHandler> logger)
    : IRequestHandler<GetExpensesQuery, Result<List<ExpenseResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<ExpenseResponse>>> Handle(GetExpensesQuery request, CancellationToken token)
    {
        if (request.Filter.From > request.Filter.To)
            return Error.Common.InvalidDateRange;

        if (request.Filter.To.DayNumber - request.Filter.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var expenses = await repository.GetList(request.Filter, token);

        if (!expenses.IsSuccess)
            logger.LogWarning("Expenses not received: {0}", expenses.Error.Message);
        else
            logger.LogInformation("Expenses received: {0}", expenses.Value!.Count);

        return expenses;
    }
}
