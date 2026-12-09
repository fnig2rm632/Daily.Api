using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeletePayDay;

public record DeletePayDayCommand(Guid UserId, DateOnly Date) : IRequest<Result>;
