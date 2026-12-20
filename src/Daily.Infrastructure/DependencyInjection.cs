using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Application.Interfaces.Security;
using Daily.Infrastructure.Data;
using Daily.Infrastructure.Persistence.Command;
using Daily.Infrastructure.Persistence.Query;
using Daily.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Daily.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<NpgsqlConnection>(_ =>
            new NpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserQueryRepository, UserQueryRepository>();
        services.AddScoped<ITaskTypeQueryRepository, TaskTypeQueryRepository>();
        services.AddScoped<ITaskQueryRepository, TaskQueryRepository>();
        services.AddScoped<IScheduleQueryRepository, ScheduleQueryRepository>();
        services.AddScoped<IExpenseTypeQueryRepository, ExpenseTypeQueryRepository>();
        services.AddScoped<IExpenseQueryRepository, ExpenseQueryRepository>();
        services.AddScoped<IEarningTypeQueryRepository, EarningTypeQueryRepository>();
        services.AddScoped<IEarningQueryRepository, EarningQueryRepository>();
        services.AddScoped<IAccountTypeQueryRepository, AccountTypeQueryRepository>();
        services.AddScoped<IPayDayQueryRepository, PayDayQueryRepository>();
        services.AddScoped<IStatsQueryRepository, StatsQueryRepository>();
        services.AddScoped<IEventTypeQueryRepository, EventTypeQueryRepository>();
        services.AddScoped<IEventQueryRepository, EventQueryRepository>();
        services.AddScoped<IUserCommandRepository, UserCommandRepository>();
        services.AddScoped<ITaskTypeCommandRepository, TaskTypeCommandRepository>();
        services.AddScoped<ITaskCommandRepository, TaskCommandRepository>();
        services.AddScoped<IScheduleCommandRepository, ScheduleCommandRepository>();
        services.AddScoped<IExpenseTypeCommandRepository, ExpenseTypeCommandRepository>();
        services.AddScoped<IExpenseCommandRepository, ExpenseCommandRepository>();
        services.AddScoped<IEarningTypeCommandRepository, EarningTypeCommandRepository>();
        services.AddScoped<IEarningCommandRepository, EarningCommandRepository>();
        services.AddScoped<IAccountTypeCommandRepository, AccountTypeCommandRepository>();
        services.AddScoped<IPayDayCommandRepository, PayDayCommandRepository>();
        services.AddScoped<IEventTypeCommandRepository, EventTypeCommandRepository>();
        services.AddScoped<IEventCommandRepository, EventCommandRepository>();

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        DatabaseInitializer.Initialize(configuration);

        return services;
    }
}
