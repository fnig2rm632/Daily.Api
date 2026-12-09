using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.DeleteExpense;

public class DeleteExpenseCommandHandler(IExpenseCommandRepository repository, ILogger<DeleteExpenseCommandHandler> logger)
    : IRequestHandler<DeleteExpenseCommand, Result>
{
    public async Task<Result> Handle(DeleteExpenseCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.EntryNotFound;

        var deleted = await repository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Expense {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Expense {0} deleted", request.Id);

        return Result.Success();
    }
}
