using Daily.Application.CQRS.Responses.Stats;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Stats.GetLoad;

public record GetLoadQuery(DateOnly From, DateOnly To) : IRequest<Result<List<LoadResponse>>>;
