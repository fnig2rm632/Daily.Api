using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.DeleteEarning;

public class DeleteEarningCommandHandler(IEarningCommandRepository repository, ILogger<DeleteEarningCommandHandler> logger)
    : IRequestHandler<DeleteEarningCommand, Result>
{
    public async Task<Result> Handle(DeleteEarningCommand request, CancellationToken token)
    {
        if (request.Id <= 0)
            return Error.Finance.EntryNotFound;

        var deleted = await repository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Earning {0} not deleted: {1}", request.Id, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Earning {0} deleted", request.Id);

        return Result.Success();
    }
}
