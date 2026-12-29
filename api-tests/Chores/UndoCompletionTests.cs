using System.Net;
using System.Net.Http.Json;
using Chorganize.Api.Chores;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Database.EntityEnums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chorganize.Api.Tests.Chores;

public class UndoCompletionTests : IClassFixture<TestApi>
{
    private static readonly DateOnly FirstDate = new DateOnly(2026, 11, 1);
    private static readonly DateOnly LastDate = new DateOnly(2026, 12, 20);

    private readonly TestApi _testApi;

    public UndoCompletionTests(TestApi testApi)
    {
        _testApi = testApi;
    }

    [Fact]
    public async Task Undoing_the_last_completion_brings_back_the_old_due_date()
    {
        const string userId = "user-who-undoes-the-last-completion";
        var choreId = await SaveChore(userId, FirstDate, LastDate);

        var response = await UndoCompletion(choreId, "2026-12-20", userId);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var chore = await GetOnlyChore(userId);
        Assert.Equal(FirstDate, chore.LastCompletedOn);
        Assert.Equal(new DateOnly(2026, 11, 22), chore.DueOn);
    }

    [Fact]
    public async Task A_chore_is_due_now_when_its_only_completion_is_undone()
    {
        const string userId = "user-who-undoes-the-only-completion";
        var choreId = await SaveChore(userId, LastDate);

        await UndoCompletion(choreId, "2026-12-20", userId);

        var chore = await GetOnlyChore(userId);
        Assert.Null(chore.LastCompletedOn);
        Assert.Null(chore.DueOn);
    }

    [Fact]
    public async Task Completions_of_other_chores_on_the_same_date_are_kept()
    {
        var choreId = await SaveChore(TestApi.UserId, LastDate);
        var otherChoreId = await SaveChore(TestApi.UserId, LastDate);

        await UndoCompletion(choreId, "2026-12-20");

        Assert.Equal(0, await CountCompletions(choreId));
        Assert.Equal(1, await CountCompletions(otherChoreId));
    }

    [Fact]
    public async Task A_date_without_a_completion_returns_not_found()
    {
        var choreId = await SaveChore(TestApi.UserId, LastDate);

        var response = await UndoCompletion(choreId, "2026-12-19");

        await AssertNotFound(response);
        Assert.Equal(1, await CountCompletions(choreId));
    }

    [Fact]
    public async Task Undoing_a_completion_of_someone_elses_chore_returns_not_found()
    {
        var choreId = await SaveChore("another-user", LastDate);

        var response = await UndoCompletion(choreId, "2026-12-20");

        await AssertNotFound(response);
        Assert.Equal(1, await CountCompletions(choreId));
    }

    [Fact]
    public async Task An_invalid_date_is_rejected()
    {
        var choreId = await SaveChore(TestApi.UserId, LastDate);

        var response = await UndoCompletion(choreId, "yesterday");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Guid> SaveChore(string userId, params DateOnly[] completionDates)
    {
        var chore = new Chore
        {
            UserId = userId,
            Name = "Clean bedsheets",
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            Completions = completionDates.Select(date => new ChoreCompletion { CompletedOn = date }).ToList()
        };

        await using var dbContext = _testApi.Database.CreateDbContext();
        dbContext.Chores.Add(chore);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return chore.Id;
    }

    private async Task<HttpResponseMessage> UndoCompletion(
        Guid choreId,
        string completedOn,
        string userId = TestApi.UserId)
    {
        return await _testApi.CreateLoggedInClient(userId).DeleteAsync(
            $"/api/chores/{choreId}/completions/{completedOn}",
            TestContext.Current.CancellationToken);
    }

    private async Task<ChoreResponse> GetOnlyChore(string userId)
    {
        var chores = await _testApi.CreateLoggedInClient(userId).GetFromJsonAsync<List<ChoreResponse>>(
            "/api/chores",
            TestApi.JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(chores);
        return Assert.Single(chores);
    }

    private static async Task AssertNotFound(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal("The chore isn't completed on this date.", problem?.Detail);
    }

    private async Task<int> CountCompletions(Guid choreId)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        return await dbContext.ChoreCompletions.CountAsync(
            completion => completion.ChoreId == choreId,
            TestContext.Current.CancellationToken);
    }
}
