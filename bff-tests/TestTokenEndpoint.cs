using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Chorganize.Bff.Tests;

// Stands in for the address in Keycloak that gives out new tokens.
public static class TestTokenEndpoint
{
    public const string ValidRefreshToken = "valid";
    public const string ExpiredRefreshToken = "expired";
    public const string RefreshTokenWhileKeycloakIsDown = "keycloak-is-down";

    public static WebApplication Create()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        var tokenEndpoint = builder.Build();
        tokenEndpoint.Run(HandleRequest);
        return tokenEndpoint;
    }

    private static async Task HandleRequest(HttpContext httpContext)
    {
        var form = await httpContext.Request.ReadFormAsync();
        var refreshToken = form["refresh_token"].ToString();

        if (refreshToken == RefreshTokenWhileKeycloakIsDown)
        {
            httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return;
        }

        var isValidRequest = form["grant_type"] == "refresh_token"
            && form["client_id"] == "chorganize-bff"
            && form["client_secret"] == "test-secret"
            && refreshToken == ValidRefreshToken;
        if (!isValidRequest)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(new { error = "invalid_grant" });
            return;
        }

        // Every token is different, so a test can tell whether the BFF saved it or asked for another one.
        await httpContext.Response.WriteAsJsonAsync(new
        {
            access_token = $"refreshed-{Guid.NewGuid()}",
            refresh_token = ValidRefreshToken,
            expires_in = 300
        });
    }
}
