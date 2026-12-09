using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class UserRepositoryTest(TestInfrastructureFixture fixture)
{
    [Fact]
    public async Task Add_Then_GetByLogin_Returns_User()
    {
        var login = TestData.Login();
        var user = User.Create(login, "hashed").Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var query = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);

        var added = await command.Add(user, CancellationToken.None);
        var received = await query.GetByLogin(login, CancellationToken.None);

        Assert.True(added.IsSuccess);
        Assert.True(received.IsSuccess);
        Assert.Equal(user.Id, received.Value!.Id);
        Assert.Equal(login, received.Value.Login);
    }

    [Fact]
    public async Task Add_Duplicate_Login_Returns_Conflict()
    {
        var login = TestData.Login();
        var first = User.Create(login, "hashed").Value!;
        var second = User.Create(login.ToUpperInvariant(), "hashed").Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);

        await command.Add(first, CancellationToken.None);
        var added = await command.Add(second, CancellationToken.None);

        Assert.False(added.IsSuccess);
        Assert.Equal(ErrorType.Conflict, added.Error.ErrorType);
        Assert.Equal(Error.User.LoginExists, added.Error);
    }

    [Fact]
    public async Task Update_Changes_Password()
    {
        var login = TestData.Login();
        var user = User.Create(login, "first-hash").Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var query = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);

        await command.Add(user, CancellationToken.None);
        user.ChangePassword("second-hash");
        var updated = await command.Update(user, CancellationToken.None);
        var loaded = await query.GetForUpdate(user.Id, CancellationToken.None);

        Assert.True(updated.IsSuccess);
        Assert.Equal("second-hash", loaded.Value!.Password);
    }

    [Fact]
    public async Task GetById_Unknown_Returns_NotFound()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var query = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);

        var received = await query.GetById(Guid.NewGuid(), CancellationToken.None);

        Assert.False(received.IsSuccess);
        Assert.Equal(ErrorType.NotFound, received.Error.ErrorType);
    }

    [Fact]
    public async Task GetAll_Returns_Added_User()
    {
        var login = TestData.Login();
        var user = User.Create(login, "hashed").Value!;

        await using var connection = await fixture.OpenConnectionAsync();
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var query = new UserQueryRepository(connection, NullLogger<UserQueryRepository>.Instance);

        await command.Add(user, CancellationToken.None);
        var users = await query.GetAll(CancellationToken.None);

        Assert.True(users.IsSuccess);
        Assert.Contains(users.Value!, x => x.Login == login);
    }
}
