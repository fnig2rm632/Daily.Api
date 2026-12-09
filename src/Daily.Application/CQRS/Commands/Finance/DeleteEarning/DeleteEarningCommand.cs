using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeleteEarning;

public record DeleteEarningCommand(long Id) : IRequest<Result>;
