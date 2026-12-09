using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.TaskType.RenameTaskType;

public record RenameTaskTypeCommand(long Id, string Title) : IRequest<Result>;
