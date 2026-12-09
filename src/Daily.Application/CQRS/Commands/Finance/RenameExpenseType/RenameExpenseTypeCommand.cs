using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.RenameExpenseType;

public record RenameExpenseTypeCommand(long Id, string Title) : IRequest<Result>;
