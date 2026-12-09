using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetAccountTypes;

public class GetAccountTypesQueryHandler(IAccountTypeQueryRepository repository, ILogger<GetAccountTypesQueryHandler> logger)
    : IRequestHandler<GetAccountTypesQuery, Result<List<AccountTypeResponse>>>
{
    public async Task<Result<List<AccountTypeResponse>>> Handle(GetAccountTypesQuery request, CancellationToken token)
    {
        var types = await repository.GetAll(token);

        if (!types.IsSuccess)
            logger.LogWarning("Account types not received: {0}", types.Error.Message);

        return types;
    }
}
