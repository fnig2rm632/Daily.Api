using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenseType;

public record GetExpenseTypeQuery(long Id) : IRequest<Result<ExpenseTypeResponse>>;
