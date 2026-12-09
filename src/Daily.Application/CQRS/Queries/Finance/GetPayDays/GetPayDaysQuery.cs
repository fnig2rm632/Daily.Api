using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetPayDays;

public record GetPayDaysQuery(Guid? UserId, DateOnly From, DateOnly To) : IRequest<Result<List<PayDayResponse>>>;
