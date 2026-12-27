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
        var properties = new AuthenticationProperties { RedirectUri = WebAppPath };
        return Challenge(properties, OpenIdConnectDefaults.AuthenticationScheme);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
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
}
