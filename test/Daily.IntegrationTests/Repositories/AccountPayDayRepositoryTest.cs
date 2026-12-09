using Daily.Application.CQRS.Queries.Finance.GetPayDays;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class AccountPayDayRepositoryTest(TestInfrastructureFixture fixture)
{
    private static readonly DateOnly Date = new(2026, 12, 15);

    [Fact]
    public async Task PayDay_Upsert_Then_List_Returns_Amount()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new PayDayCommandRepository(connection, NullLogger<PayDayCommandRepository>.Instance);
        var query = new PayDayQueryRepository(connection, NullLogger<PayDayQueryRepository>.Instance);

        await command.Upsert(PayDay.Create(userId, Date, 60000m).Value!, CancellationToken.None);
        var list = await query.GetList(userId, Date, Date, CancellationToken.None);

        var item = Assert.Single(list.Value!);
        Assert.Equal(60000m, item.Amount);
        Assert.Equal(userId, item.UserId);
    }

    [Fact]
    public async Task PayDay_Upsert_Same_Date_Updates_Amount()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new PayDayCommandRepository(connection, NullLogger<PayDayCommandRepository>.Instance);
        var query = new PayDayQueryRepository(connection, NullLogger<PayDayQueryRepository>.Instance);

        await command.Upsert(PayDay.Create(userId, Date, 100m).Value!, CancellationToken.None);
        await command.Upsert(PayDay.Create(userId, Date, 250m).Value!, CancellationToken.None);

        var list = await query.GetList(userId, Date, Date, CancellationToken.None);

        Assert.Equal(250m, Assert.Single(list.Value!).Amount);
    }

    [Fact]
    public async Task Delete_PayDay_Removes_Row()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var command = new PayDayCommandRepository(connection, NullLogger<PayDayCommandRepository>.Instance);
        var query = new PayDayQueryRepository(connection, NullLogger<PayDayQueryRepository>.Instance);

        await command.Upsert(PayDay.Create(userId, Date, 100m).Value!, CancellationToken.None);
        var deleted = await command.Delete(userId, Date, CancellationToken.None);
        var secondDelete = await command.Delete(userId, Date, CancellationToken.None);
        var list = await query.GetList(userId, Date, Date, CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.Equal(Error.Finance.PayDayNotFound, secondDelete.Error);
        Assert.Empty(list.Value!);
    }

    [Fact]
    public async Task Delete_AccountType_In_Use_Returns_Conflict()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);

        var accountCommand = new AccountTypeCommandRepository(connection, NullLogger<AccountTypeCommandRepository>.Instance);
        var account = await accountCommand.Add(AccountType.Create(TestData.Title("acc")).Value!, CancellationToken.None);

        var earningType = EarningType.Create(TestData.Title("earn")).Value!;
        var earningTypeCommand = new EarningTypeCommandRepository(connection, NullLogger<EarningTypeCommandRepository>.Instance);
        var earningTypeId = await earningTypeCommand.Add(earningType, CancellationToken.None);

        var earningCommand = new EarningCommandRepository(connection, NullLogger<EarningCommandRepository>.Instance);
        await earningCommand.Add(
            EarningLog.Create(Date, earningTypeId.Value, userId, account.Value, account.Value, 100m).Value!,
            CancellationToken.None);

        var deleted = await accountCommand.Delete(account.Value, CancellationToken.None);

        Assert.False(deleted.IsSuccess);
        Assert.Equal(Error.Finance.InUse, deleted.Error);
    }

    private static async Task<Guid> CreateUserAsync(NpgsqlConnection connection)
    {
        var user = User.Create(TestData.Login(), "hashed").Value!;
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var added = await command.Add(user, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return user.Id;
    }
}
