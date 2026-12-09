using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenses;

public record GetExpensesQuery(ExpenseFilter Filter) : IRequest<Result<List<ExpenseResponse>>>;
