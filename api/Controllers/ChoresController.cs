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
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChoreResponse>> CreateChore(
        CreateChoreRequest request,
        CancellationToken cancellationToken)
    {
        var chore = await _choreService.CreateChore(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, chore);
    }
}
