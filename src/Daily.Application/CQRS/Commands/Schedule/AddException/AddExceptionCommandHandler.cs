using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Schedule.AddException;

public class AddExceptionCommandHandler(
    IUserQueryRepository userQueryRepository,
    IScheduleCommandRepository commandRepository,
    ILogger<AddExceptionCommandHandler> logger)
    : IRequestHandler<AddExceptionCommand, Result<ScheduleExceptionResponse>>
{
    public async Task<Result<ScheduleExceptionResponse>> Handle(AddExceptionCommand request, CancellationToken token)
    {
        var user = await userQueryRepository.GetById(request.UserId, token);

        if (!user.IsSuccess)
        {
            logger.LogWarning("Exception rejected: user {0} not found", request.UserId);

            return user.Error;
        }

        var kind = ParseKind(request.Kind);

        if (kind is null)
        {
            logger.LogWarning("Exception rejected: unknown kind {0}", request.Kind);

            return Error.Schedule.InvalidKind(request.Kind);
        }

        var exception = ScheduleException.Create(request.UserId, request.Date, kind.Value, request.Note);

        if (!exception.IsSuccess)
        {
            logger.LogWarning("Exception rejected: {0}", exception.Error.Message);

            return exception.Error;
        }

        var added = await commandRepository.AddException(exception.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Exception for user {0} not added: {1}", request.UserId, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Exception for user {0} on {1} added with kind {2}", request.UserId, request.Date, request.Kind);

        return ScheduleExceptionResponse.From(added.Value, request.UserId, request.Date, request.Kind.ToLowerInvariant(), request.Note);
    }

    private static ExceptionKind? ParseKind(string kind) => kind.ToLowerInvariant() switch
    {
        "work" => ExceptionKind.Work,
        "off" => ExceptionKind.Off,
        _ => null
    };
}
