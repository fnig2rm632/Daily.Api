using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.StartTask;

public record StartTaskCommand(long Id) : IRequest<Result>;
