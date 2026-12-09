using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.CreateEarningType;

public record CreateEarningTypeCommand(string Title) : IRequest<Result<EarningTypeResponse>>;
