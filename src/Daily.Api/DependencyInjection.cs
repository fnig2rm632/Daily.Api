using Daily.Api.Security;
using Microsoft.AspNetCore.Authentication;

namespace Daily.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddAuthentication(BasicAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(
                BasicAuthenticationHandler.SchemeName, null);

        services.AddAuthorization();

        return services;
    }
}
