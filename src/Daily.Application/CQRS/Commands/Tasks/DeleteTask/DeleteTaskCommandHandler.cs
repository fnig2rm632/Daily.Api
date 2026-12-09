using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.DeleteTask;

public class DeleteTaskCommandHandler(
    ITaskCommandRepository commandRepository,
    ILogger<DeleteTaskCommandHandler> logger)
    : IRequestHandler<DeleteTaskCommand, Result>
{
    public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
        {
            logger.LogWarning("Task id {0} is invalid", request.Id);

            return Error.Task.TaskNotFound;
        }

        var deleted = await commandRepository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Task {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Task {0} deleted", request.Id);

        return Result.Success();
    }
}
