using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.CreateExpenseType;

public class CreateExpenseTypeCommandHandler(
    IExpenseTypeCommandRepository repository,
    ILogger<CreateExpenseTypeCommandHandler> logger)
    : IRequestHandler<CreateExpenseTypeCommand, Result<ExpenseTypeResponse>>
{
    public async Task<Result<ExpenseTypeResponse>> Handle(CreateExpenseTypeCommand request, CancellationToken token)
    {
        var type = ExpenseType.Create(request.Title);

        if (!type.IsSuccess)
        {
            logger.LogWarning("Expense type creation rejected: {0}", type.Error.Message);

            return type.Error;
        }

        var added = await repository.Add(type.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Expense type {0} not created: {1}", request.Title, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Expense type {0} created with id {1}", request.Title, added.Value);

        return ExpenseTypeResponse.From(added.Value, type.Value!.Title);
    }
}
