using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Daily.Application.CQRS.Queries.Auth.AuthenticateUser;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Daily.Api.Security;

public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    IMediator mediator)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, loggerFactory, encoder)
{
    public const string SchemeName = "Basic";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var header))
            return AuthenticateResult.NoResult();

        if (!AuthenticationHeaderValue.TryParse(header, out var parsed))
            return AuthenticateResult.Fail("Invalid authorization header");

        if (!SchemeName.Equals(parsed.Scheme, StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(parsed.Parameter))
            return AuthenticateResult.NoResult();

        string decoded;

        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(parsed.Parameter));
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("Invalid authorization header");
        }

        var separator = decoded.IndexOf(':');

        if (separator <= 0)
            return AuthenticateResult.Fail("Invalid credentials format");

        var login = decoded[..separator];
        var password = decoded[(separator + 1)..];

        var result = await mediator.Send(new AuthenticateUserQuery(login, password));

        if (!result.IsSuccess)
            return AuthenticateResult.Fail(result.Error.Message);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, result.Value!.Id.ToString()),
            new Claim(ClaimTypes.Name, result.Value.Login)
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return AuthenticateResult.Success(ticket);
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"daily\", charset=\"UTF-8\"";
        Response.StatusCode = StatusCodes.Status401Unauthorized;

        return Task.CompletedTask;
    }
}
