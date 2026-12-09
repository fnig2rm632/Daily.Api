using Daily.Application.CQRS.Responses.User;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IUserQueryRepository
{
    Task<Result<UserResponse>> GetById(Guid id, CancellationToken token);
    Task<Result<UserResponse>> GetByLogin(string login, CancellationToken token);
    Task<Result<List<UserResponse>>> GetAll(CancellationToken token);
    Task<Result<User>> GetForUpdate(Guid id, CancellationToken token);
    Task<Result<User>> GetForUpdateByLogin(string login, CancellationToken token);
}
