using Chorganize.Api.Chores;
using Microsoft.AspNetCore.Mvc;

namespace Chorganize.Api.Controllers;

[ApiController]
[Route("api/chores")]
public class ChoresController : ControllerBase
{
    private readonly ChoreService _choreService;

    public ChoresController(ChoreService choreService)
    {
        _choreService = choreService;
    }

    [HttpPost]
    [EndpointSummary("Create a chore")]
    [EndpointDescription(
        "Creates a chore that repeats at a fixed interval, such as every 3 weeks. " +
        "If you send the date it was last completed, that date is saved as the first completion in its history.")]
    [ProducesResponseType<ChoreResponse>(StatusCodes.Status201Created, Description = "The chore was created.")]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        Description = "The input is invalid. The errors field explains what is wrong with each field.")]
    public async Task<ActionResult<ChoreResponse>> CreateChore(
        CreateChoreRequest request,
        CancellationToken cancellationToken)
    {
        var chore = await _choreService.CreateChore(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, chore);
    }
}
