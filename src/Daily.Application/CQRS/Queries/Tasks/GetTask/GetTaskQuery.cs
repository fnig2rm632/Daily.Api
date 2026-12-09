using Daily.Application.CQRS.Responses.Tasks;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Tasks.GetTask;

public record GetTaskQuery(long Id) : IRequest<Result<TaskResponse>>;
