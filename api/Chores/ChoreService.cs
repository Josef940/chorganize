using System.Net;
using Chorganize.Api.Database;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Errors;
using Chorganize.Api.Users;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Chorganize.Api.Chores;

public class ChoreService
{
    // Keeps the list short enough to return all of a user's chores at once.
    private const int MaxChoresPerUser = 200;

    private readonly ChorganizeDbContext _dbContext;
    private readonly CurrentUser _currentUser;

    public ChoreService(ChorganizeDbContext dbContext, CurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<List<ChoreResponse>> GetChores(CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();

        var chores = await _dbContext.Chores
            .Where(chore => chore.UserId == userId)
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
            .ToList();
    }

    public async Task<ChoreResponse> CreateChore(CreateChoreRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();

        var choreCount = await _dbContext.Chores.CountAsync(chore => chore.UserId == userId, cancellationToken);
        if (choreCount >= MaxChoresPerUser)
        {
            throw new HttpException(HttpStatusCode.Conflict, $"You can't have more than {MaxChoresPerUser} chores.");
        }

        var chore = new Chore
        {
            UserId = userId,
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
        var userId = _currentUser.GetUserId();

        var chore = await _dbContext.Chores.SingleOrDefaultAsync(
            chore => chore.Id == choreId && chore.UserId == userId,
            cancellationToken);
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

    public async Task UndoCompletion(Guid choreId, DateOnly completedOn, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();

        // Deletes directly in the database, so nothing goes wrong when two simultaneous requests undo the same completion.
        var deletedCount = await _dbContext.ChoreCompletions
            .Where(completion => completion.ChoreId == choreId && completion.CompletedOn == completedOn)
            .Where(completion => _dbContext.Chores.Any(
                chore => chore.Id == completion.ChoreId && chore.UserId == userId))
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount == 0)
        {
            throw new HttpException(HttpStatusCode.NotFound, "The chore isn't completed on this date.");
        }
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
