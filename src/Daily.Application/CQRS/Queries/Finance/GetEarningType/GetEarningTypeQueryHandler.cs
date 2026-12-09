using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Finance.GetEarningType;

public class GetEarningTypeQueryHandler(IEarningTypeQueryRepository repository, ILogger<GetEarningTypeQueryHandler> logger)
    : IRequestHandler<GetEarningTypeQuery, Result<EarningTypeResponse>>
{
    public async Task<Result<EarningTypeResponse>> Handle(GetEarningTypeQuery request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.TypeNotFound;

        var type = await repository.GetById(request.Id, token);

        if (!type.IsSuccess)
            logger.LogWarning("Earning type {0} not received: {1}", request.Id, type.Error.Message);

        return type;
    }
}
