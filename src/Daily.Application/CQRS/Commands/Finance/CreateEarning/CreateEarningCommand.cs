using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.CreateEarning;

public record CreateEarningCommand(
    DateOnly Date,
    long EarningTypeId,
    Guid UserId,
    long AccountInId,
    long AccountOutId,
    decimal Cost,
    string? Description) : IRequest<Result<EarningResponse>>;
