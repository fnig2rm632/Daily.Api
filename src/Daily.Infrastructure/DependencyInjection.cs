using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Daily.Infrastructure.Data;
using Npgsql;

namespace Daily.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<NpgsqlConnection>(_ =>
            new NpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));

        DatabaseInitializer.Initialize(configuration);

        return services;
    }
}
