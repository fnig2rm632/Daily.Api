using Daily.Application.CQRS.Responses.TaskType;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.TaskType.GetTaskTypes;

public record GetTaskTypesQuery : IRequest<Result<List<TaskTypeResponse>>>;
