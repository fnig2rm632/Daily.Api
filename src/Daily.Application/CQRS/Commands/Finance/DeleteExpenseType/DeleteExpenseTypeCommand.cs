using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeleteExpenseType;

public record DeleteExpenseTypeCommand(long Id) : IRequest<Result>;
