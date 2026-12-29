using Chorganize.Api.Chores;
using Microsoft.AspNetCore.Mvc;

namespace Chorganize.Api.Controllers;

[ApiController]
[Route("api/chores")]
[ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "The access token is missing or invalid.")]
public class ChoresController : ControllerBase
{
    private readonly ChoreService _choreService;

    public ChoresController(ChoreService choreService)
    {
        _choreService = choreService;
    }

    [HttpGet]
    [EndpointSummary("List chores")]
    [EndpointDescription(
        "Returns all your chores, with the ones that are due first at the top. " +
        "Chores that have never been completed are due now, so they come before all others.")]
    [ProducesResponseType<List<ChoreResponse>>(
        StatusCodes.Status200OK,
        Description = "The chores, or an empty list if there are none.")]
    public async Task<ActionResult<List<ChoreResponse>>> GetChores(CancellationToken cancellationToken)
    {
        var chores = await _choreService.GetChores(cancellationToken);
        return Ok(chores);
    }

    [HttpPost]
    [EndpointSummary("Create a chore")]
    [EndpointDescription(
        "Creates a chore that repeats at a fixed interval, such as every 3 weeks. " +
        "If you send the date it was last completed, that date is saved as the first completion in its history. " +
        "You can have up to 200 chores.")]
    [ProducesResponseType<ChoreResponse>(StatusCodes.Status201Created, Description = "The chore was created.")]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        Description = "The input is invalid. The errors field explains what is wrong with each field.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, Description = "You already have 200 chores.")]
    public async Task<ActionResult<ChoreResponse>> CreateChore(
        CreateChoreRequest request,
        CancellationToken cancellationToken)
    {
        var chore = await _choreService.CreateChore(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, chore);
    }

    [HttpPost("{choreId}/completions")]
    [EndpointSummary("Complete a chore")]
    [EndpointDescription(
        "Marks a chore as done on a date and returns it with its new due date. " +
        "An earlier date can be added to the history, but the due date always follows the latest completion.")]
    [ProducesResponseType<ChoreResponse>(StatusCodes.Status200OK, Description = "The chore was completed.")]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        Description = "The input is invalid. The errors field explains what is wrong with each field.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The chore doesn't exist, or belongs to someone else.")]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status409Conflict,
        Description = "The chore is already completed on this date.")]
    public async Task<ActionResult<ChoreResponse>> CompleteChore(
        Guid choreId,
        CompleteChoreRequest request,
        CancellationToken cancellationToken)
    {
        var chore = await _choreService.CompleteChore(choreId, request, cancellationToken);
        return Ok(chore);
    }

    [HttpDelete("{choreId}/completions/{completedOn}")]
    [EndpointSummary("Undo a completion")]
    [EndpointDescription(
        "Removes the completion on a date, such as 2026-12-28. " +
        "The due date follows the latest completion that is left, or the chore is due now if there are none.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "The completion was removed.")]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        Description = "The input is invalid. The errors field explains what is wrong with each field.")]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound,
        Description = "The chore isn't completed on this date, doesn't exist, or belongs to someone else.")]
    public async Task<IActionResult> UndoCompletion(
        Guid choreId,
        DateOnly completedOn,
        CancellationToken cancellationToken)
    {
        await _choreService.UndoCompletion(choreId, completedOn, cancellationToken);
        return NoContent();
    }
}
