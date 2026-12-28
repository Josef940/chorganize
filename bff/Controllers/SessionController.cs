using System.Security.Claims;
using Chorganize.Bff.Sessions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chorganize.Bff.Controllers;

[ApiController]
[Route("bff")]
public class SessionController : ControllerBase
{
    private const string WebAppPath = "/";

    [HttpGet("login")]
    public IActionResult Login()
    {
        var properties = new AuthenticationProperties
        {
            RedirectUri = WebAppPath,
            // Keeps the user logged in when the browser is closed.
            IsPersistent = true
        };
        return Challenge(properties, OpenIdConnectDefaults.AuthenticationScheme);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // The browser doesn't send the cookie when another website makes this call. Signing out anyway would delete the
        // cookie, so other websites could log the user out.
        if (User.Identity?.IsAuthenticated != true)
        {
            return LocalRedirect(WebAppPath);
        }

        var properties = new AuthenticationProperties { RedirectUri = WebAppPath };
        return SignOut(
            properties,
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpGet("user")]
    public ActionResult<UserResponse> GetUser()
    {
        return Ok(new UserResponse
        {
            Name = User.FindFirstValue("name"),
            Email = User.FindFirstValue("email")
        });
    }

    // Without this, unknown /bff addresses would be forwarded to the web app and return a page.
    [Route("{**unknownPath}")]
    public IActionResult HandleUnknownPath()
    {
        return NotFound();
    }
}
