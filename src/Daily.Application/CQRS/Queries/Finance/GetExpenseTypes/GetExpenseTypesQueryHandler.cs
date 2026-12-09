using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetExpenseTypes;

public class GetExpenseTypesQueryHandler(IExpenseTypeQueryRepository repository, ILogger<GetExpenseTypesQueryHandler> logger)
    : IRequestHandler<GetExpenseTypesQuery, Result<List<ExpenseTypeResponse>>>
{
    public async Task<Result<List<ExpenseTypeResponse>>> Handle(GetExpenseTypesQuery request, CancellationToken token)
    {
        var types = await repository.GetAll(token);

        if (!types.IsSuccess)
            logger.LogWarning("Expense types not received: {0}", types.Error.Message);
        else
            logger.LogInformation("Expense types received: {0}", types.Value!.Count);

        return types;
    }
}
