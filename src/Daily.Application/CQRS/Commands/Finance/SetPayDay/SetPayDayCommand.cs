using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.SetPayDay;

public record SetPayDayCommand(Guid UserId, DateOnly Date, decimal Amount) : IRequest<Result<PayDayResponse>>;
