using Daily.Application.CQRS.Responses.Stats;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Stats.GetTaskBreakdown;

public record GetTaskBreakdownQuery(DateOnly From, DateOnly To, string GroupBy)
    : IRequest<Result<List<BreakdownResponse>>>;
