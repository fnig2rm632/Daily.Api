using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeleteExpense;

public record DeleteExpenseCommand(long Id) : IRequest<Result>;
