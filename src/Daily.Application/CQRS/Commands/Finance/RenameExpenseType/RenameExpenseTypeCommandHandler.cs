using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.RenameExpenseType;

public class RenameExpenseTypeCommandHandler(
    IExpenseTypeQueryRepository queryRepository,
    IExpenseTypeCommandRepository commandRepository,
    ILogger<RenameExpenseTypeCommandHandler> logger)
    : IRequestHandler<RenameExpenseTypeCommand, Result>
{
    public async Task<Result> Handle(RenameExpenseTypeCommand request, CancellationToken token)
    {
        var type = await queryRepository.GetForUpdate(request.Id, token);

        if (!type.IsSuccess)
        {
            logger.LogWarning("Expense type {0} not found for rename", request.Id);

            return type.Error;
        }

        var renamed = type.Value!.ChangeTitle(request.Title);

        if (!renamed.IsSuccess)
            return renamed;

        var updated = await commandRepository.Update(type.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Expense type {0} not renamed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Expense type {0} renamed to {1}", request.Id, request.Title);

        return Result.Success();
    }
}
