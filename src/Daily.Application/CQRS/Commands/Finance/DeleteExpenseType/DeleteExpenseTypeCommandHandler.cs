using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.DeleteExpenseType;

public class DeleteExpenseTypeCommandHandler(
    IExpenseTypeCommandRepository repository,
    ILogger<DeleteExpenseTypeCommandHandler> logger)
    : IRequestHandler<DeleteExpenseTypeCommand, Result>
{
    public async Task<Result> Handle(DeleteExpenseTypeCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.TypeNotFound;

        var deleted = await repository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Expense type {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Expense type {0} deleted", request.Id);

        return Result.Success();
    }
}
