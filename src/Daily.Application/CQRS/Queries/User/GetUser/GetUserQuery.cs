using Daily.Application.CQRS.Responses.User;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.User.GetUser;

public record GetUserQuery(Guid Id) : IRequest<Result<UserResponse>>;
