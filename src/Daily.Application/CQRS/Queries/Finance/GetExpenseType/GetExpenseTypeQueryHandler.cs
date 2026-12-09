using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenseType;

public class GetExpenseTypeQueryHandler(IExpenseTypeQueryRepository repository, ILogger<GetExpenseTypeQueryHandler> logger)
    : IRequestHandler<GetExpenseTypeQuery, Result<ExpenseTypeResponse>>
{
    public async Task<Result<ExpenseTypeResponse>> Handle(GetExpenseTypeQuery request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.TypeNotFound;

        var type = await repository.GetById(request.Id, token);

        if (!type.IsSuccess)
            logger.LogWarning("Expense type {0} not received: {1}", request.Id, type.Error.Message);

        return type;
    }
}
