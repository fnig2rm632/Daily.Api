using Daily.Application.CQRS.Responses.User;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.User.GetUsers;

public class GetUsersQueryHandler(IUserQueryRepository repository, ILogger<GetUsersQueryHandler> logger)
    : IRequestHandler<GetUsersQuery, Result<List<UserResponse>>>
{
    public async Task<Result<List<UserResponse>>> Handle(GetUsersQuery request, CancellationToken token)
    {
        var users = await repository.GetAll(token);

        if (!users.IsSuccess)
            logger.LogWarning("Users not received: {0}", users.Error.Message);
        else
            logger.LogInformation("Users received: {0}", users.Value!.Count);

        return users;
    }
}
