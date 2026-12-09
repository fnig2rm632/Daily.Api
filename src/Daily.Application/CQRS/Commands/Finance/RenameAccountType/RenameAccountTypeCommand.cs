using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.RenameAccountType;

public record RenameAccountTypeCommand(long Id, string Title) : IRequest<Result>;
