using Daily.Application.CQRS.Responses.Finance;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.SetPayDay;

public class SetPayDayCommandHandler(
    IUserQueryRepository userQueryRepository,
    IPayDayCommandRepository commandRepository,
    ILogger<SetPayDayCommandHandler> logger)
    : IRequestHandler<SetPayDayCommand, Result<PayDayResponse>>
{
    public async Task<Result<PayDayResponse>> Handle(SetPayDayCommand request, CancellationToken token)
    {
        var user = await userQueryRepository.GetById(request.UserId, token);

        if (!user.IsSuccess)
            return user.Error;

        var payDay = PayDay.Create(request.UserId, request.Date, request.Amount);

        if (!payDay.IsSuccess)
        {
            logger.LogWarning("Pay day rejected: {0}", payDay.Error.Message);

            return payDay.Error;
        }

        var saved = await commandRepository.Upsert(payDay.Value!, token);

        if (!saved.IsSuccess)
        {
            logger.LogWarning("Pay day {0} not saved: {1}", request.Date, saved.Error.Message);

            return saved.Error;
        }

        logger.LogInformation("Pay day {0} set to {1} for user {2}", request.Date, request.Amount, request.UserId);

        return PayDayResponse.From(request.UserId, request.Date, request.Amount);
    }
}
