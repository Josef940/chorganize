using System.Globalization;
using Microsoft.AspNetCore.Authentication;

namespace Chorganize.Bff.Sessions;

public static class SessionTokens
{
    public const string AccessTokenName = "access_token";
    public const string RefreshTokenName = "refresh_token";
    public const string IdTokenName = "id_token";
    public const string ExpiresAtName = "expires_at";

    public static bool IsAccessTokenExpiredIn(TimeSpan timeFromNow, AuthenticationProperties properties)
    {
        var hasExpiry = DateTimeOffset.TryParse(
            properties.GetTokenValue(ExpiresAtName),
            CultureInfo.InvariantCulture,
            out var expiresAt);

        return !hasExpiry || expiresAt < DateTimeOffset.UtcNow.Add(timeFromNow);
    }
}
