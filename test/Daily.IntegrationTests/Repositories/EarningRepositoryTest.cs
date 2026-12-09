using Dapper;
using Daily.Application.CQRS.Queries.Finance.GetEarnings;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class EarningRepositoryTest(TestInfrastructureFixture fixture)
{
    private static readonly DateOnly Date = new(2026, 12, 10);

    [Fact]
    public async Task Add_Earning_Then_List_Returns_It_With_Type_Title()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var title = TestData.Title("earning");
        var typeId = await CreateTypeAsync(connection, title);
        var accountId = await CreateAccountTypeAsync(connection);

        var command = new EarningCommandRepository(connection, NullLogger<EarningCommandRepository>.Instance);
        var query = new EarningQueryRepository(connection, NullLogger<EarningQueryRepository>.Instance);

        var earning = EarningLog.Create(Date, typeId, userId, accountId, accountId, 50000m, "зарплата").Value!;
        var added = await command.Add(earning, CancellationToken.None);

        var list = await query.GetList(new EarningFilter(Date, Date, userId, null), CancellationToken.None);

        Assert.True(added.IsSuccess);
        var item = Assert.Single(list.Value!);
        Assert.Equal(title, item.EarningTypeTitle);
        Assert.Equal(50000m, item.Cost);
        Assert.Equal(accountId, item.AccountInId);
    }

    [Fact]
    public async Task Delete_Earning_Removes_It()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var typeId = await CreateTypeAsync(connection, TestData.Title("del"));
        var accountId = await CreateAccountTypeAsync(connection);

        var command = new EarningCommandRepository(connection, NullLogger<EarningCommandRepository>.Instance);
        var query = new EarningQueryRepository(connection, NullLogger<EarningQueryRepository>.Instance);

        var added = await command.Add(
            EarningLog.Create(Date, typeId, userId, accountId, accountId, 100m).Value!,
            CancellationToken.None);

        var deleted = await command.Delete(added.Value, CancellationToken.None);
        var list = await query.GetList(new EarningFilter(Date, Date, userId, null), CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.Empty(list.Value!);
    }

    [Fact]
    public async Task Delete_Type_In_Use_Returns_Conflict()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var typeId = await CreateTypeAsync(connection, TestData.Title("inuse"));
        var accountId = await CreateAccountTypeAsync(connection);

        var earningCommand = new EarningCommandRepository(connection, NullLogger<EarningCommandRepository>.Instance);
        var typeCommand = new EarningTypeCommandRepository(connection, NullLogger<EarningTypeCommandRepository>.Instance);

        await earningCommand.Add(
            EarningLog.Create(Date, typeId, userId, accountId, accountId, 700m).Value!,
            CancellationToken.None);

        var deleted = await typeCommand.Delete(typeId, CancellationToken.None);

        Assert.False(deleted.IsSuccess);
        Assert.Equal(Error.Finance.InUse, deleted.Error);
    }

    [Fact]
    public async Task Summary_Kind_Earning_Groups_By_Category()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var title = TestData.Title("esum");
        var typeId = await CreateTypeAsync(connection, title);
        var accountId = await CreateAccountTypeAsync(connection);

        var earningCommand = new EarningCommandRepository(connection, NullLogger<EarningCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        await earningCommand.Add(
            EarningLog.Create(Date, typeId, userId, accountId, accountId, 1000m).Value!,
            CancellationToken.None);
        await earningCommand.Add(
            EarningLog.Create(Date, typeId, userId, accountId, accountId, 1500m).Value!,
            CancellationToken.None);

        var summary = await query.GetSummary(Date, Date, "category", "earning", CancellationToken.None);

        Assert.True(summary.IsSuccess);
        var group = summary.Value!.Groups.Single(item => item.Title == title);
        Assert.Equal(2500m, group.Amount);
        Assert.Equal(2, group.Count);
    }

    private static async Task<Guid> CreateUserAsync(NpgsqlConnection connection)
    {
        var user = User.Create(TestData.Login(), "hashed").Value!;
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var added = await command.Add(user, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return user.Id;
    }

    private static async Task<long> CreateTypeAsync(NpgsqlConnection connection, string title)
    {
        var type = EarningType.Create(title).Value!;
        var command = new EarningTypeCommandRepository(connection, NullLogger<EarningTypeCommandRepository>.Instance);
        var added = await command.Add(type, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return added.Value;
    }

    private static async Task<long> CreateAccountTypeAsync(NpgsqlConnection connection)
    {
        var title = TestData.Title("account");

        return await connection.ExecuteScalarAsync<long>(
            "insert into account_types (title) values (@title) returning id",
            new { title });
    }
}
