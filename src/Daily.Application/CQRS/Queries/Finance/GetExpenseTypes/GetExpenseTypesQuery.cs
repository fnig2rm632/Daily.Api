using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenseTypes;

public record GetExpenseTypesQuery : IRequest<Result<List<ExpenseTypeResponse>>>;
