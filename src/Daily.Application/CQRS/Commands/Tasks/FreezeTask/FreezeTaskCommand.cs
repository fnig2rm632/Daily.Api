using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.FreezeTask;

public record FreezeTaskCommand(long Id) : IRequest<Result>;
