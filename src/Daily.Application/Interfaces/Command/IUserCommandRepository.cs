using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IUserCommandRepository
{
    Task<Result> Add(User user, CancellationToken token);
    Task<Result> Update(User user, CancellationToken token);
}
