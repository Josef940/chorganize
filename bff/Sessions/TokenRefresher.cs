using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Chorganize.Bff.Sessions;

public class TokenRefresher
{
    private const string AccessTokenName = "access_token";
    private const string RefreshTokenName = "refresh_token";
    private const string IdTokenName = "id_token";
    private const string ExpiresAtName = "expires_at";

    private static readonly TimeSpan RefreshBeforeExpiry = TimeSpan.FromMinutes(1);

    private readonly OpenIdConnectOptions _keycloakOptions;
    private readonly ILogger<TokenRefresher> _logger;

    public TokenRefresher(IOptionsMonitor<OpenIdConnectOptions> keycloakOptions, ILogger<TokenRefresher> logger)
    {
        _keycloakOptions = keycloakOptions.Get(OpenIdConnectDefaults.AuthenticationScheme);
        _logger = logger;
    }

    public async Task RefreshIfNeeded(CookieValidatePrincipalContext session)
    {
        if (!IsAccessTokenAboutToExpire(session.Properties))
        {
            return;
        }

        var refreshToken = session.Properties.GetTokenValue(RefreshTokenName);
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            await EndSession(session);
            return;
        }

        var cancellationToken = session.HttpContext.RequestAborted;
        OpenIdConnectMessage tokenResponse;
        try
        {
            tokenResponse = await RequestNewTokens(refreshToken, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // Keycloak may only be down for a moment, so that shouldn't log everyone out.
            _logger.LogError(exception, "The access token couldn't be refreshed.");
            return;
        }

        // Keycloak returns this when the login has expired or was ended.
        if (tokenResponse.Error == "invalid_grant")
        {
            await EndSession(session);
            return;
        }

        if (string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
        {
            _logger.LogError("Keycloak didn't return an access token. The error was {Error}.", tokenResponse.Error);
            return;
        }

        SaveNewTokens(session, tokenResponse);
    }

    private static bool IsAccessTokenAboutToExpire(AuthenticationProperties properties)
    {
        var hasExpiry = DateTimeOffset.TryParse(
            properties.GetTokenValue(ExpiresAtName),
            CultureInfo.InvariantCulture,
            out var expiresAt);

        return !hasExpiry || expiresAt < DateTimeOffset.UtcNow.Add(RefreshBeforeExpiry);
    }

    private async Task<OpenIdConnectMessage> RequestNewTokens(string refreshToken, CancellationToken cancellationToken)
    {
        if (_keycloakOptions.ConfigurationManager == null)
        {
            throw new InvalidOperationException("The Keycloak configuration is missing.");
        }

        var keycloakConfiguration = await _keycloakOptions.ConfigurationManager.GetConfigurationAsync(cancellationToken);

        var tokenRequest = new OpenIdConnectMessage
        {
            GrantType = OpenIdConnectGrantTypes.RefreshToken,
            RefreshToken = refreshToken,
            ClientId = _keycloakOptions.ClientId,
            ClientSecret = _keycloakOptions.ClientSecret
        };

        using var response = await _keycloakOptions.Backchannel.PostAsync(
            keycloakConfiguration.TokenEndpoint,
            new FormUrlEncodedContent(tokenRequest.Parameters),
            cancellationToken);

        // A 400 response explains why Keycloak refused. Every other error means that something is broken.
        if (response.StatusCode != HttpStatusCode.BadRequest)
        {
            response.EnsureSuccessStatusCode();
        }

        return new OpenIdConnectMessage(await response.Content.ReadAsStringAsync(cancellationToken));
    }

    private static void SaveNewTokens(CookieValidatePrincipalContext session, OpenIdConnectMessage tokenResponse)
    {
        var secondsUntilExpiry = int.Parse(tokenResponse.ExpiresIn, CultureInfo.InvariantCulture);
        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(secondsUntilExpiry);

        session.Properties.UpdateTokenValue(AccessTokenName, tokenResponse.AccessToken);
        session.Properties.UpdateTokenValue(ExpiresAtName, expiresAt.ToString("o", CultureInfo.InvariantCulture));

        // Keycloak may leave these out, and then the old ones are still the right ones.
        if (!string.IsNullOrWhiteSpace(tokenResponse.RefreshToken))
        {
            session.Properties.UpdateTokenValue(RefreshTokenName, tokenResponse.RefreshToken);
        }

        if (!string.IsNullOrWhiteSpace(tokenResponse.IdToken))
        {
            session.Properties.UpdateTokenValue(IdTokenName, tokenResponse.IdToken);
        }

        // Saves the changed session in the session store.
        session.ShouldRenew = true;
    }

    private static async Task EndSession(CookieValidatePrincipalContext session)
    {
        session.RejectPrincipal();
        await session.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
