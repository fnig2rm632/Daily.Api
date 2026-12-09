using Dapper;
using Daily.Application.CQRS.Responses.User;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Query;

public class UserQueryRepository(NpgsqlConnection connection, ILogger<UserQueryRepository> logger) : IUserQueryRepository
{
    public async Task<Result<UserResponse>> GetById(Guid id, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, login
                                 from main.users
                                 where id = @id::uuid";

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var user = await connection.QuerySingleOrDefaultAsync<UserResponse>(command);

            if (user is null)
                return Error.User.UserNotFound;

            return user;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive user {UserId}", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving user {UserId}", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving user {UserId}", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<UserResponse>> GetByLogin(string login, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, login
                                 from main.users
                                 where lower(login) = lower(@login)";

            var command = new CommandDefinition(sql, new { login }, cancellationToken: token);

            var user = await connection.QuerySingleOrDefaultAsync<UserResponse>(command);

            if (user is null)
                return Error.User.UserNotFound;

            return user;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive user by login {Login}", login);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving user by login {Login}", login);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving user by login {Login}", login);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<List<UserResponse>>> GetAll(CancellationToken token)
    {
        try
        {
            const string sql = @"select id, login
                                 from main.users
                                 order by login";

            var command = new CommandDefinition(sql, cancellationToken: token);

            var users = await connection.QueryAsync<UserResponse>(command);

            return users.ToList();
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to receive users");

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while receiving users");

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while receiving users");

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<User>> GetForUpdate(Guid id, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, login, password
                                 from main.users
                                 where id = @id::uuid";

            var command = new CommandDefinition(sql, new { id }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<UserRow>(command);

            if (row is null)
                return Error.User.UserNotFound;

            return User.Create(row.Id, row.Login, row.Password);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load user {UserId} for update", id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading user {UserId} for update", id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading user {UserId} for update", id);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result<User>> GetForUpdateByLogin(string login, CancellationToken token)
    {
        try
        {
            const string sql = @"select id, login, password
                                 from main.users
                                 where lower(login) = lower(@login)";

            var command = new CommandDefinition(sql, new { login }, cancellationToken: token);

            var row = await connection.QuerySingleOrDefaultAsync<UserRow>(command);

            if (row is null)
                return Error.User.UserNotFound;

            return User.Create(row.Id, row.Login, row.Password);
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to load user by login {Login} for update", login);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while loading user by login {Login} for update", login);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while loading user by login {Login} for update", login);

            return Error.Database.InternalServer;
        }
    }

    private sealed class UserRow
    {
        public Guid Id { get; init; }
        public string Login { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}
