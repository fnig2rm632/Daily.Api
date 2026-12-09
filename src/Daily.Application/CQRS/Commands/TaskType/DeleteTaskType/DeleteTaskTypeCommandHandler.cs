using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.TaskType.DeleteTaskType;

public class DeleteTaskTypeCommandHandler(
    ITaskTypeCommandRepository commandRepository,
    ILogger<DeleteTaskTypeCommandHandler> logger)
    : IRequestHandler<DeleteTaskTypeCommand, Result>
{
    public async Task<Result> Handle(DeleteTaskTypeCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
        {
            logger.LogWarning("Task type id {0} is invalid", request.Id);

            return Error.TaskType.TaskTypeNotFound;
        }

        var deleted = await commandRepository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Task type {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Task type {0} deleted", request.Id);

        return Result.Success();
    }
}
