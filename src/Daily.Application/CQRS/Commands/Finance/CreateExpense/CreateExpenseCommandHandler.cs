using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.CreateExpense;

public class CreateExpenseCommandHandler(
    IExpenseTypeQueryRepository typeQueryRepository,
    IExpenseCommandRepository commandRepository,
    ILogger<CreateExpenseCommandHandler> logger)
    : IRequestHandler<CreateExpenseCommand, Result<ExpenseResponse>>
{
    public async Task<Result<ExpenseResponse>> Handle(CreateExpenseCommand request, CancellationToken token)
    {
        var type = await typeQueryRepository.GetById(request.ExpenseTypeId, token);

        if (!type.IsSuccess)
        {
            logger.LogWarning("Expense creation rejected: type {0} not found", request.ExpenseTypeId);

            return type.Error;
        }

        var expense = ExpenseLog.Create(request.Date, request.ExpenseTypeId, request.UserId, request.Cost, request.Description);

        if (!expense.IsSuccess)
        {
            logger.LogWarning("Expense creation rejected: {0}", expense.Error.Message);

            return expense.Error;
        }

        var added = await commandRepository.Add(expense.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Expense not created: {0}", added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Expense {0} created for user {1} with cost {2}", added.Value, request.UserId, request.Cost);

        return ExpenseResponse.From(
            added.Value,
            request.Date,
            request.ExpenseTypeId,
            type.Value!.Title,
            request.UserId,
            request.Cost,
            request.Description);
    }
}
