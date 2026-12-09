using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.User.RenameUser;

public record RenameUserCommand(Guid Id, string Login) : IRequest<Result>;
