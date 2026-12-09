using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.CreateAccountType;

public class CreateAccountTypeCommandHandler(
    IAccountTypeCommandRepository repository,
    ILogger<CreateAccountTypeCommandHandler> logger)
    : IRequestHandler<CreateAccountTypeCommand, Result<AccountTypeResponse>>
{
    public async Task<Result<AccountTypeResponse>> Handle(CreateAccountTypeCommand request, CancellationToken token)
    {
        var type = AccountType.Create(request.Title);

        if (!type.IsSuccess)
            return type.Error;

        var added = await repository.Add(type.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Account type {0} not created: {1}", request.Title, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Account type {0} created with id {1}", request.Title, added.Value);

        return AccountTypeResponse.From(added.Value, type.Value!.Title);
    }
}
