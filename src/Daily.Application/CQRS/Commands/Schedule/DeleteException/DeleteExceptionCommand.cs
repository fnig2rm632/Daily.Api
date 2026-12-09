using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Schedule.DeleteException;

public record DeleteExceptionCommand(Guid UserId, DateOnly Date) : IRequest<Result>;
