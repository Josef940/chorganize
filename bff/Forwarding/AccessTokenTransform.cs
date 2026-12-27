using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Yarp.ReverseProxy.Transforms;

namespace Chorganize.Bff.Forwarding;

public class AccessTokenTransform : RequestTransform
{
    public override async ValueTask ApplyAsync(RequestTransformContext context)
    {
        // The API identifies the user by the token. The cookie must never leave the BFF.
        context.ProxyRequest.Headers.Remove("Cookie");

        var accessToken = await context.HttpContext.GetTokenAsync("access_token");
        context.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }
}
