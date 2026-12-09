using Daily.Application.CQRS.Queries.Finance.GetExpenses;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace Daily.IntegrationTests.Repositories;

[Collection("Integration Tests")]
public class ExpenseRepositoryTest(TestInfrastructureFixture fixture)
{
    private static readonly DateOnly Date = new(2026, 12, 5);

    [Fact]
    public async Task Add_Expense_Then_List_Returns_It_With_Type_Title()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var title = TestData.Title("expense");
        var typeId = await CreateTypeAsync(connection, title);

        var command = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        var expense = ExpenseLog.Create(Date, typeId, userId, 1250.50m, "продукты").Value!;
        var added = await command.Add(expense, CancellationToken.None);

        var filter = new ExpenseFilter(Date, Date, userId, null);
        var list = await query.GetList(filter, CancellationToken.None);

        Assert.True(added.IsSuccess);
        Assert.True(list.IsSuccess);
        var item = Assert.Single(list.Value!);
        Assert.Equal(title, item.ExpenseTypeTitle);
        Assert.Equal(1250.50m, item.Cost);
        Assert.Equal("продукты", item.Description);
    }

    [Fact]
    public async Task List_Filters_By_Type()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var firstType = await CreateTypeAsync(connection, TestData.Title("first"));
        var secondType = await CreateTypeAsync(connection, TestData.Title("second"));

        var command = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        await command.Add(ExpenseLog.Create(Date, firstType, userId, 100m).Value!, CancellationToken.None);
        await command.Add(ExpenseLog.Create(Date, secondType, userId, 200m).Value!, CancellationToken.None);

        var filter = new ExpenseFilter(Date, Date, userId, firstType);
        var list = await query.GetList(filter, CancellationToken.None);

        var item = Assert.Single(list.Value!);
        Assert.Equal(firstType, item.ExpenseTypeId);
        Assert.Equal(100m, item.Cost);
    }

    [Fact]
    public async Task Summary_By_Category_Sums_Amounts()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var title = TestData.Title("sum");
        var typeId = await CreateTypeAsync(connection, title);

        var command = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        await command.Add(ExpenseLog.Create(Date, typeId, userId, 300m).Value!, CancellationToken.None);
        await command.Add(ExpenseLog.Create(Date, typeId, userId, 200m).Value!, CancellationToken.None);

        var summary = await query.GetSummary(Date, Date, "category", "expense", CancellationToken.None);

        Assert.True(summary.IsSuccess);
        var group = summary.Value!.Groups.Single(item => item.Title == title);
        Assert.Equal(500m, group.Amount);
        Assert.Equal(2, group.Count);
    }

    [Fact]
    public async Task Summary_By_User_Groups_By_Login()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var login = TestData.Login();
        var userId = await CreateUserAsync(connection, login);
        var typeId = await CreateTypeAsync(connection, TestData.Title("bylogin"));

        var command = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        await command.Add(ExpenseLog.Create(Date, typeId, userId, 400m).Value!, CancellationToken.None);

        var summary = await query.GetSummary(Date, Date, "user", "expense", CancellationToken.None);

        Assert.True(summary.IsSuccess);
        var group = summary.Value!.Groups.Single(item => item.Title == login);
        Assert.Equal(400m, group.Amount);
    }

    [Fact]
    public async Task Delete_Expense_Removes_It()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var typeId = await CreateTypeAsync(connection, TestData.Title("del"));

        var command = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var query = new ExpenseQueryRepository(connection, NullLogger<ExpenseQueryRepository>.Instance);

        var added = await command.Add(ExpenseLog.Create(Date, typeId, userId, 50m).Value!, CancellationToken.None);
        var deleted = await command.Delete(added.Value, CancellationToken.None);

        var list = await query.GetList(new ExpenseFilter(Date, Date, userId, null), CancellationToken.None);

        Assert.True(deleted.IsSuccess);
        Assert.Empty(list.Value!);
    }

    [Fact]
    public async Task Delete_Type_In_Use_Returns_Conflict()
    {
        await using var connection = await fixture.OpenConnectionAsync();
        var userId = await CreateUserAsync(connection);
        var typeId = await CreateTypeAsync(connection, TestData.Title("inuse"));

        var expenseCommand = new ExpenseCommandRepository(connection, NullLogger<ExpenseCommandRepository>.Instance);
        var typeCommand = new ExpenseTypeCommandRepository(connection, NullLogger<ExpenseTypeCommandRepository>.Instance);

        await expenseCommand.Add(ExpenseLog.Create(Date, typeId, userId, 90m).Value!, CancellationToken.None);
        var deleted = await typeCommand.Delete(typeId, CancellationToken.None);

        Assert.False(deleted.IsSuccess);
        Assert.Equal(ErrorType.Conflict, deleted.Error.ErrorType);
        Assert.Equal(Error.Finance.InUse, deleted.Error);
    }

    private static async Task<Guid> CreateUserAsync(NpgsqlConnection connection, string? login = null)
    {
        var user = User.Create(login ?? TestData.Login(), "hashed").Value!;
        var command = new UserCommandRepository(connection, NullLogger<UserCommandRepository>.Instance);
        var added = await command.Add(user, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return user.Id;
    }

    private static async Task<long> CreateTypeAsync(NpgsqlConnection connection, string title)
    {
        var type = ExpenseType.Create(title).Value!;
        var command = new ExpenseTypeCommandRepository(connection, NullLogger<ExpenseTypeCommandRepository>.Instance);
        var added = await command.Add(type, CancellationToken.None);

        Assert.True(added.IsSuccess);

        return added.Value;
    }
}
