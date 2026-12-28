using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace Chorganize.Bff.Sessions;

/// <summary>
/// Sends the user back to the front page when a login is refused or interrupted, instead of showing a server error.
/// </summary>
public class LoginFailureEvents : OpenIdConnectEvents
{
    private const string FrontPageWithMessage = "/?loginFailed";

    public override Task AccessDenied(AccessDeniedContext context)
    {
        context.Response.Redirect(FrontPageWithMessage);
        context.HandleResponse();
        return Task.CompletedTask;
    }

    public override Task RemoteFailure(RemoteFailureContext context)
    {
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<LoginFailureEvents>>();
        logger.LogWarning(context.Failure, "A login was not completed.");

        context.Response.Redirect(FrontPageWithMessage);
        context.HandleResponse();
        return Task.CompletedTask;
    }
}
