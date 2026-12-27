using System.Net;
using Chorganize.Api.Errors;

namespace Chorganize.Api.Users;

public class CurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetUserId()
    {
        var userId = _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new HttpException(HttpStatusCode.Unauthorized, "The access token doesn't say who the user is.");
        }

        return userId;
    }
}
