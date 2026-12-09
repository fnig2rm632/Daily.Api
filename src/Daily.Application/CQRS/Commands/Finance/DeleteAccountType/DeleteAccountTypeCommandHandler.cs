using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.DeleteAccountType;

public class DeleteAccountTypeCommandHandler(
    IAccountTypeCommandRepository repository,
    ILogger<DeleteAccountTypeCommandHandler> logger)
    : IRequestHandler<DeleteAccountTypeCommand, Result>
{
    public async Task<Result> Handle(DeleteAccountTypeCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.TypeNotFound;

        var deleted = await repository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Account type {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Account type {0} deleted", request.Id);

        return Result.Success();
    }
}
