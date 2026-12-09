
using Dapper;
using Xunit;

namespace Daily.IntegrationTests;

[Collection("Integration Tests")]
public class InfrastructureSmokeTest(TestInfrastructureFixture fixture)
{
    [Fact]
    public async Task Migrations_Create_Schema_And_Seed_Statuses()
    {
        await using var connection = await fixture.OpenConnectionAsync();

        var statuses = (await connection.QueryAsync<string>("select title from status_types order by id")).ToList();
        var tables = (await connection.QueryAsync<string>(
            "select table_name from information_schema.tables where table_schema = 'main'")).ToList();

        Assert.Equal(new[] { "new", "in-progress", "complete", "frozen" }, statuses);
        Assert.Equal(12, tables.Count);
    }
}
