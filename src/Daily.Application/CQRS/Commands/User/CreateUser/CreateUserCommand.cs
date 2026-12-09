using Daily.Application.CQRS.Responses.User;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.User.CreateUser;

public record CreateUserCommand(string Login, string Password) : IRequest<Result<UserResponse>>;
