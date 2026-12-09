using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeleteEarningType;

public record DeleteEarningTypeCommand(long Id) : IRequest<Result>;
