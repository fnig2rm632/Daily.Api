
using Daily.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace Daily.IntegrationTests;

public sealed class TestInfrastructureFixture : IAsyncLifetime
{
    private PostgreSqlContainer Postgres { get; } = new PostgreSqlBuilder("postgres:16")
        .WithDatabase("daily_test")
        .WithUsername("daily_test_user")
        .WithPassword("daily_test_password")
        .Build();

    public async Task InitializeAsync()
    {
        await Postgres.StartAsync();
        InitializeSchema();
    }

    public async Task DisposeAsync()
    {
        await Postgres.DisposeAsync();
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync()
    {
        var connection = new NpgsqlConnection(Postgres.GetConnectionString() + ";Search Path=main");
        await connection.OpenAsync();

        return connection;
    }

    private void InitializeSchema()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = Postgres.GetConnectionString()
            })
            .Build();

        DatabaseInitializer.Initialize(configuration);
    }
}
