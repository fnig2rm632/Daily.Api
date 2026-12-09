using Daily.Application.CQRS.Queries.Finance.GetExpenses;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;

namespace Daily.Application.Interfaces.Query;

public interface IExpenseQueryRepository
{
    Task<Result<List<ExpenseResponse>>> GetList(ExpenseFilter filter, CancellationToken token);
    Task<Result<SummaryResponse>> GetSummary(DateOnly from, DateOnly to, string groupBy, string kind, CancellationToken token);
}
