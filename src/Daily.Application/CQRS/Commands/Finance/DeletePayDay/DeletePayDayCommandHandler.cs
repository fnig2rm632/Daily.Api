using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.DeletePayDay;

public class DeletePayDayCommandHandler(
    IPayDayCommandRepository repository,
    ILogger<DeletePayDayCommandHandler> logger)
    : IRequestHandler<DeletePayDayCommand, Result>
{
    public async Task<Result> Handle(DeletePayDayCommand request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty)
            return Error.User.EmptyId;

        var deleted = await repository.Delete(request.UserId, request.Date, token);

        if (!deleted.IsSuccess)
        {
            logger.LogWarning("Pay day {0} of user {1} not deleted: {2}", request.Date, request.UserId, deleted.Error.Message);

            return deleted;
        }

        logger.LogInformation("Pay day {0} of user {1} deleted", request.Date, request.UserId);

        return Result.Success();
    }
}
