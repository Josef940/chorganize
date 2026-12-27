using System.Net;
using Chorganize.Api.Database;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
            .Select(chore => new ChoreResponse
            {
                Id = chore.Id,
                Name = chore.Name,
                IntervalCount = chore.IntervalCount,
                IntervalUnit = chore.IntervalUnit,
                LastCompletedOn = chore.LastCompletedOn,
                DueOn = ChoreDueDate.Calculate(chore.LastCompletedOn, chore.IntervalCount, chore.IntervalUnit)
            })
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

        return CreateChoreResponse(chore, request.LastCompletedOn);
    }

    public async Task<ChoreResponse> CompleteChore(
        Guid choreId,
        CompleteChoreRequest request,
        CancellationToken cancellationToken)
    {
        var chore = await _dbContext.Chores.SingleOrDefaultAsync(chore => chore.Id == choreId, cancellationToken);
        if (chore == null)
        {
            throw new HttpException(HttpStatusCode.NotFound, "The chore doesn't exist.");
        }

        _dbContext.ChoreCompletions.Add(new ChoreCompletion { ChoreId = choreId, CompletedOn = request.CompletedOn });
        await SaveNewCompletion(cancellationToken);

        var lastCompletedOn = await _dbContext.ChoreCompletions
            .Where(completion => completion.ChoreId == choreId)
            .MaxAsync(completion => completion.CompletedOn, cancellationToken);

        return CreateChoreResponse(chore, lastCompletedOn);
    }

    private async Task SaveNewCompletion(CancellationToken cancellationToken)
    {
        // The database checks for duplicates, because two simultaneous requests could both pass a check made here.
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            throw new HttpException(HttpStatusCode.Conflict, "The chore is already completed on this date.");
        }
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }

    private static ChoreResponse CreateChoreResponse(Chore chore, DateOnly? lastCompletedOn)
    {
        return new ChoreResponse
        {
            Id = chore.Id,
            Name = chore.Name,
            IntervalCount = chore.IntervalCount,
            IntervalUnit = chore.IntervalUnit,
            LastCompletedOn = lastCompletedOn,
            DueOn = ChoreDueDate.Calculate(lastCompletedOn, chore.IntervalCount, chore.IntervalUnit)
        };
    }
}
