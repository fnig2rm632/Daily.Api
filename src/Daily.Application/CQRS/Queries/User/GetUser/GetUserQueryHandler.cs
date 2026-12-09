using Daily.Application.CQRS.Responses.User;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.User.GetUser;

public class GetUserQueryHandler(IUserQueryRepository repository, ILogger<GetUserQueryHandler> logger)
    : IRequestHandler<GetUserQuery, Result<UserResponse>>
{
    public async Task<Result<UserResponse>> Handle(GetUserQuery request, CancellationToken token)
    {
        if (request.Id == Guid.Empty)
        {
            logger.LogWarning("User id is empty");

            return Error.User.EmptyId;
        }

        var user = await repository.GetById(request.Id, token);

        if (!user.IsSuccess)
            logger.LogWarning("User {0} not received: {1}", request.Id, user.Error.Message);
        else
            logger.LogInformation("User {0} received", request.Id);

        return user;
    }
}
