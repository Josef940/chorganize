using Chorganize.Api.Database;
using Chorganize.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chorganize.Api.Chores;

public class ChoreService
{
    private const int MaxListedChores = 200;

    private readonly ChorganizeDbContext _dbContext;

    public ChoreService(ChorganizeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ChoreResponse>> GetChores(CancellationToken cancellationToken)
    {
        var chores = await _dbContext.Chores
            .Select(chore => new
            {
                chore.Id,
                chore.Name,
                chore.IntervalCount,
                chore.IntervalUnit,
                LastCompletedOn = chore.Completions.Max(completion => (DateOnly?)completion.CompletedOn)
            })
            .ToListAsync(cancellationToken);

        // Chores without a due date are due now. Sorting puts null first, so they end up at the top.
        return chores
            .Select(chore => new ChoreResponse(
                chore.Id,
                chore.Name,
                chore.IntervalCount,
                chore.IntervalUnit,
                chore.LastCompletedOn,
                ChoreDueDate.Calculate(chore.LastCompletedOn, chore.IntervalCount, chore.IntervalUnit)))
            .OrderBy(chore => chore.DueOn)
            .ThenBy(chore => chore.Name)
            .Take(MaxListedChores)
            .ToList();
    }

    public async Task<ChoreResponse> CreateChore(CreateChoreRequest request, CancellationToken cancellationToken)
    {
        var chore = new Chore
        {
            Name = request.Name,
            IntervalCount = request.IntervalCount,
            IntervalUnit = request.IntervalUnit
        };

        if (request.LastCompletedOn.HasValue)
        {
            chore.Completions.Add(new ChoreCompletion { CompletedOn = request.LastCompletedOn.Value });
        }

        _dbContext.Chores.Add(chore);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ChoreResponse(
            chore.Id,
            chore.Name,
            chore.IntervalCount,
            chore.IntervalUnit,
            request.LastCompletedOn,
            ChoreDueDate.Calculate(request.LastCompletedOn, chore.IntervalCount, chore.IntervalUnit));
    }
}
