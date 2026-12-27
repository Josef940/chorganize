using Chorganize.Api.Database.Entities;
using Chorganize.Api.Database.EntityEnums;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Chorganize.Api.Tests.Database;

public class ChoreCompletionTests : IClassFixture<TestDatabase>
{
    private static readonly DateOnly Monday = new DateOnly(2026, 12, 21);
    private static readonly DateOnly Tuesday = new DateOnly(2026, 12, 22);

    private readonly TestDatabase _testDatabase;

    public ChoreCompletionTests(TestDatabase testDatabase)
    {
        _testDatabase = testDatabase;
    }

    [Fact]
    public async Task A_chore_cannot_be_completed_twice_on_the_same_day()
    {
        var choreId = await SaveChoreCompletedOn(Monday);

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => SaveCompletion(choreId, Monday));

        var databaseException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, databaseException.SqlState);
    }

    [Fact]
    public async Task A_chore_can_be_completed_on_different_days()
    {
        var choreId = await SaveChoreCompletedOn(Monday);

        await SaveCompletion(choreId, Tuesday);

        await using var dbContext = _testDatabase.CreateDbContext();
        var completionCount = await dbContext.ChoreCompletions.CountAsync(
            completion => completion.ChoreId == choreId,
            TestContext.Current.CancellationToken);
        Assert.Equal(2, completionCount);
    }

    private async Task<Guid> SaveChoreCompletedOn(DateOnly completedOn)
    {
        var chore = new Chore
        {
            UserId = "test-user",
            Name = "Clean bedsheets",
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            Completions = [new ChoreCompletion { CompletedOn = completedOn }]
        };

        await using var dbContext = _testDatabase.CreateDbContext();
        dbContext.Chores.Add(chore);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return chore.Id;
    }

    private async Task SaveCompletion(Guid choreId, DateOnly completedOn)
    {
        await using var dbContext = _testDatabase.CreateDbContext();
        dbContext.ChoreCompletions.Add(new ChoreCompletion { ChoreId = choreId, CompletedOn = completedOn });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
