using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.CreateEarningType;

public class CreateEarningTypeCommandHandler(
    IEarningTypeCommandRepository repository,
    ILogger<CreateEarningTypeCommandHandler> logger)
    : IRequestHandler<CreateEarningTypeCommand, Result<EarningTypeResponse>>
{
    public async Task<Result<EarningTypeResponse>> Handle(CreateEarningTypeCommand request, CancellationToken token)
    {
        var type = EarningType.Create(request.Title);

        if (!type.IsSuccess)
            return type.Error;

        var added = await repository.Add(type.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Earning type {0} not created: {1}", request.Title, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Earning type {0} created with id {1}", request.Title, added.Value);

        return EarningTypeResponse.From(added.Value, type.Value!.Title);
    }
}
