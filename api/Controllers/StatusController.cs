using Microsoft.AspNetCore.Mvc;

namespace Chorganize.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public ActionResult<StatusResponse> GetStatus()
    {
        return Ok(new StatusResponse { Status = "ok" });
    }
}
