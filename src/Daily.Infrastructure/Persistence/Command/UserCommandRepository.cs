using Dapper;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Daily.Infrastructure.Persistence.Command;

public class UserCommandRepository(NpgsqlConnection connection, ILogger<UserCommandRepository> logger) : IUserCommandRepository
{
    public async Task<Result> Add(User user, CancellationToken token)
    {
        try
        {
            const string sql = @"insert into main.users (id, login, password)
                                 values (@Id, @Login, @Password)";

            var parameters = new { user.Id, user.Login, user.Password };
            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.Database.NoCompleted;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "User with login {Login} already exists", user.Login);

            return Error.User.LoginExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to create user {Login}", user.Login);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while creating user {Login}", user.Login);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while creating user {Login}", user.Login);

            return Error.Database.InternalServer;
        }
    }

    public async Task<Result> Update(User user, CancellationToken token)
    {
        try
        {
            const string sql = @"update main.users
                                 set login = @Login,
                                     password = @Password
                                 where id = @Id::uuid";

            var parameters = new { user.Id, user.Login, user.Password };
            var command = new CommandDefinition(sql, parameters, cancellationToken: token);

            var result = await connection.ExecuteAsync(command);

            if (result == 0)
                return Error.User.UserNotFound;

            return Result.Success();
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            logger.LogWarning(exception, "User with login {Login} already exists", user.Login);

            return Error.User.LoginExists;
        }
        catch (NpgsqlException exception)
        {
            logger.LogError(exception, "Failed to update user {UserId}", user.Id);

            return Error.Database.ConnectionFailed;
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Timeout while updating user {UserId}", user.Id);

            return Error.Database.TimeoutGateway;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while updating user {UserId}", user.Id);

            return Error.Database.InternalServer;
        }
    }
}
