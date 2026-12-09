using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Schedule.DeleteException;

public class DeleteExceptionCommandHandler(
    IScheduleCommandRepository commandRepository,
    ILogger<DeleteExceptionCommandHandler> logger)
    : IRequestHandler<DeleteExceptionCommand, Result>
{
    public async Task<Result> Handle(DeleteExceptionCommand request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty)
            return Error.User.EmptyId;

        var deleted = await commandRepository.DeleteException(request.UserId, request.Date, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Exception of user {0} on {1} not deleted: {2}",
                request.UserId, request.Date, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Exception of user {0} on {1} deleted", request.UserId, request.Date);

        return Result.Success();
    }
}
