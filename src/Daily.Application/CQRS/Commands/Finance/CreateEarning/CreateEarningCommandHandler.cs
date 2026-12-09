using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.CreateEarning;

public class CreateEarningCommandHandler(
    IEarningTypeQueryRepository typeQueryRepository,
    IEarningCommandRepository commandRepository,
    ILogger<CreateEarningCommandHandler> logger)
    : IRequestHandler<CreateEarningCommand, Result<EarningResponse>>
{
    public async Task<Result<EarningResponse>> Handle(CreateEarningCommand request, CancellationToken token)
    {
        var type = await typeQueryRepository.GetById(request.EarningTypeId, token);

        if (!type.IsSuccess)
            return type.Error;

        var earning = EarningLog.Create(
            request.Date,
            request.EarningTypeId,
            request.UserId,
            request.AccountInId,
            request.AccountOutId,
            request.Cost,
            request.Description);

        if (!earning.IsSuccess)
        {
            logger.LogWarning("Earning creation rejected: {0}", earning.Error.Message);

            return earning.Error;
        }

        var added = await commandRepository.Add(earning.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Earning not created: {0}", added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Earning {0} created for user {1} with cost {2}", added.Value, request.UserId, request.Cost);

        return EarningResponse.From(
            added.Value,
            request.Date,
            request.EarningTypeId,
            type.Value!.Title,
            request.UserId,
            request.AccountInId,
            request.AccountOutId,
            request.Cost,
            request.Description);
    }
}
