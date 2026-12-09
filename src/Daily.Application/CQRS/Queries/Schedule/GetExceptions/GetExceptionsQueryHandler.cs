using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Schedule.GetExceptions;

public class GetExceptionsQueryHandler(IScheduleQueryRepository repository, ILogger<GetExceptionsQueryHandler> logger)
    : IRequestHandler<GetExceptionsQuery, Result<List<ScheduleExceptionResponse>>>
{
    public async Task<Result<List<ScheduleExceptionResponse>>> Handle(GetExceptionsQuery request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty)
            return Error.User.EmptyId;

        if (request.From is not null && request.To is not null && request.From > request.To)
            return Error.Common.InvalidDateRange;

        var exceptions = await repository.GetExceptions(request.UserId, request.From, request.To, token);

        if (!exceptions.IsSuccess)
            logger.LogWarning("Schedule exceptions of user {0} not received: {1}", request.UserId, exceptions.Error.Message);
        else
            logger.LogInformation("Schedule exceptions of user {0} received: {1}", request.UserId, exceptions.Value!.Count);

        return exceptions;
    }
}
