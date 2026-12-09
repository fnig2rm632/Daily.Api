using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetEarningTypes;

public class GetEarningTypesQueryHandler(IEarningTypeQueryRepository repository, ILogger<GetEarningTypesQueryHandler> logger)
    : IRequestHandler<GetEarningTypesQuery, Result<List<EarningTypeResponse>>>
{
    public async Task<Result<List<EarningTypeResponse>>> Handle(GetEarningTypesQuery request, CancellationToken token)
    {
        var types = await repository.GetAll(token);

        if (!types.IsSuccess)
            logger.LogWarning("Earning types not received: {0}", types.Error.Message);

        return types;
    }
}
