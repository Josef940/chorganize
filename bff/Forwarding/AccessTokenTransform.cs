using System.Net.Http.Headers;
using Chorganize.Bff.Sessions;
using Microsoft.AspNetCore.Authentication;
using Yarp.ReverseProxy.Transforms;

namespace Chorganize.Bff.Forwarding;

public class AccessTokenTransform : RequestTransform
{
    public override async ValueTask ApplyAsync(RequestTransformContext context)
    {
        // The API identifies the user by the token. The cookie must never leave the BFF.
        context.ProxyRequest.Headers.Remove("Cookie");

        var session = await context.HttpContext.AuthenticateAsync();
        if (session.Properties == null || SessionTokens.IsAccessTokenExpiredIn(TimeSpan.Zero, session.Properties))
        {
            // The token is only still expired here when Keycloak is down. The API would answer 401, and then the user
            // would look logged out. Setting a status code stops the call from being forwarded.
            context.HttpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return;
        }

        var accessToken = session.Properties.GetTokenValue(SessionTokens.AccessTokenName);
        context.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }
}
