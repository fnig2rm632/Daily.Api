using Daily.Application.CQRS.Responses.User;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.User.GetUsers;

public record GetUsersQuery : IRequest<Result<List<UserResponse>>>;
