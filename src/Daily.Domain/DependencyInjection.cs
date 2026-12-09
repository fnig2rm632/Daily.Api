using Microsoft.Extensions.DependencyInjection;

namespace Daily.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        return services;
    }
}
