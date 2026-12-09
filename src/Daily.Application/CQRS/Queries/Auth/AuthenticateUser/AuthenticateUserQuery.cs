using Daily.Application.CQRS.Responses.User;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Auth.AuthenticateUser;

public record AuthenticateUserQuery(string Login, string Password) : IRequest<Result<UserResponse>>;
