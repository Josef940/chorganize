using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Chorganize.Bff.Tests;

// Stands in for the real API, and answers with what the BFF sent to it.
public static class TestApi
{
    public static WebApplication Create()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        var api = builder.Build();
        api.Run(httpContext => httpContext.Response.WriteAsJsonAsync(new ReceivedApiCall
        {
            Method = httpContext.Request.Method,
            Path = httpContext.Request.Path.ToString(),
            Authorization = httpContext.Request.Headers.Authorization.ToString(),
            Cookie = httpContext.Request.Headers.Cookie.ToString()
        }));
        return api;
    }
}
