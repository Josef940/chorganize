namespace Chorganize.Bff.Forwarding;

public class CsrfHeaderCheck
{
    public const string HeaderName = "X-Csrf";

    private readonly RequestDelegate _next;

    public CsrfHeaderCheck(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        // Browsers don't let other websites add this header, so they can't make calls on the user's behalf.
        var isApiCall = httpContext.Request.Path.StartsWithSegments("/api");
        if (isApiCall && !httpContext.Request.Headers.ContainsKey(HeaderName))
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(httpContext);
    }
}
