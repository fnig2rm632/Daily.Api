using Daily.Application.CQRS.Queries.Auth.AuthenticateUser;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Daily.Infrastructure.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Daily.IntegrationTests.Authentication;

[Collection("Integration Tests")]
public class AuthenticationTest(TestInfrastructureFixture fixture)
{
    [Fact]
    public async Task Correct_Password_Authenticates_User()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var hasher = new BcryptPasswordHasher();
        var login = TestData.Login();
        var user = User.Create(login, hasher.Hash("secret")).Value!;

        var userCommand = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var userQuery = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);
        await userCommand.Add(user, CancellationToken.None);

        var handler = new AuthenticateUserQueryHandler(userQuery, hasher, NullLogger<AuthenticateUserQueryHandler>.Instance);
        var result = await handler.Handle(new AuthenticateUserQuery(login, "secret"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value!.Id);
        Assert.Equal(login, result.Value.Login);
    }

    [Fact]
    public async Task Wrong_Password_Returns_Unauthorized()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var hasher = new BcryptPasswordHasher();
        var login = TestData.Login();
        var user = User.Create(login, hasher.Hash("secret")).Value!;

        var userCommand = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var userQuery = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);
        await userCommand.Add(user, CancellationToken.None);

        var handler = new AuthenticateUserQueryHandler(userQuery, hasher, NullLogger<AuthenticateUserQueryHandler>.Instance);
        var result = await handler.Handle(new AuthenticateUserQuery(login, "wrong"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Unauthorized, result.Error.ErrorType);
        Assert.Equal(Error.User.InvalidCredentials, result.Error);
    }

    [Fact]
    public async Task Unknown_Login_Returns_Unauthorized_Not_NotFound()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var hasher = new BcryptPasswordHasher();
        var userQuery = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);

        var handler = new AuthenticateUserQueryHandler(userQuery, hasher, NullLogger<AuthenticateUserQueryHandler>.Instance);
        var result = await handler.Handle(new AuthenticateUserQuery(TestData.Login(), "secret"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Unauthorized, result.Error.ErrorType);
    }
}
