using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.CreateExpense;

public record CreateExpenseCommand(DateOnly Date, long ExpenseTypeId, Guid UserId, decimal Cost, string? Description)
    : IRequest<Result<ExpenseResponse>>;
