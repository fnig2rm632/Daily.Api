using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.DeleteTask;

public record DeleteTaskCommand(long Id) : IRequest<Result>;
