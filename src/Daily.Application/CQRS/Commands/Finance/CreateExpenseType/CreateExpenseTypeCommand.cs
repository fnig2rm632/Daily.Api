using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.CreateExpenseType;

public record CreateExpenseTypeCommand(string Title) : IRequest<Result<ExpenseTypeResponse>>;
