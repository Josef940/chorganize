using Chorganize.Api.Database;
using Chorganize.Api.Database.Entities;

namespace Chorganize.Api.Chores;

public class ChoreService
{
    private readonly ChorganizeDbContext _dbContext;

    public ChoreService(ChorganizeDbContext dbContext)
    {
        _dbContext = dbContext;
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
            request.LastCompletedOn);
    }
}
