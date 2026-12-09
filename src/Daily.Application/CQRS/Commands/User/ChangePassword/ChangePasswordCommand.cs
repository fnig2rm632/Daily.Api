using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.User.ChangePassword;

public record ChangePasswordCommand(Guid Id, string Password) : IRequest<Result>;
