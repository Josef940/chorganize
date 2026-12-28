using System.Net;
using System.Net.Http.Json;
using System.Text;
using Chorganize.Api.Chores;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Database.EntityEnums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chorganize.Api.Tests.Chores;

public class CompleteChoreTests : IClassFixture<TestApi>
{
    private readonly TestApi _testApi;

    public CompleteChoreTests(TestApi testApi)
    {
        _testApi = testApi;
    }

    [Fact]
    public async Task Completing_a_chore_restarts_the_interval_from_that_date()
    {
        var choreId = await SaveChoreCompletedOn(new DateOnly(2026, 11, 1));

        var response = await CompleteChore(choreId, new DateOnly(2026, 12, 20));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expectedChore = new ChoreResponse
        {
            Id = choreId,
            Name = "Clean bedsheets",
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            LastCompletedOn = new DateOnly(2026, 12, 20),
            DueOn = new DateOnly(2027, 1, 10)
        };
        Assert.Equal(expectedChore, await ReadChore(response));
        Assert.Equal(2, await CountCompletions(choreId));
    }

    [Fact]
    public async Task An_earlier_date_is_added_to_the_history_without_changing_the_due_date()
    {
        var choreId = await SaveChoreCompletedOn(new DateOnly(2026, 12, 20));

        var response = await CompleteChore(choreId, new DateOnly(2026, 11, 1));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var chore = await ReadChore(response);
        Assert.Equal(new DateOnly(2026, 12, 20), chore.LastCompletedOn);
        Assert.Equal(new DateOnly(2027, 1, 10), chore.DueOn);
        Assert.Equal(2, await CountCompletions(choreId));
    }

    [Fact]
    public async Task Completing_a_chore_twice_at_the_same_moment_only_counts_once()
    {
        var choreId = await SaveChoreCompletedOn(new DateOnly(2026, 11, 1));
        var completedOn = new DateOnly(2026, 12, 20);

        var responses = await Task.WhenAll(CompleteChore(choreId, completedOn), CompleteChore(choreId, completedOn));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        var conflict = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
        await AssertProblem(conflict, "The chore is already completed on this date.");
        Assert.Equal(2, await CountCompletions(choreId));
    }

    [Fact]
    public async Task Completing_a_chore_that_does_not_exist_returns_not_found()
    {
        var response = await CompleteChore(Guid.NewGuid(), new DateOnly(2026, 12, 20));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertProblem(response, "The chore doesn't exist.");
    }

    [Fact]
    public async Task Completing_someone_elses_chore_returns_not_found()
    {
        var choreId = await SaveChoreCompletedOn(new DateOnly(2026, 11, 1), "another-user");

        var response = await CompleteChore(choreId, new DateOnly(2026, 12, 20));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertProblem(response, "The chore doesn't exist.");
        Assert.Equal(1, await CountCompletions(choreId));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "completedOn": "yesterday" }""")]
    [InlineData("""{ "completedOn": "9999-12-31" }""")]
    public async Task Invalid_input_is_rejected(string invalidCompletionJson)
    {
        var choreId = await SaveChoreCompletedOn(new DateOnly(2026, 11, 1));

        var response = await PostCompletion(choreId, invalidCompletionJson);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(1, await CountCompletions(choreId));
    }

    private async Task<Guid> SaveChoreCompletedOn(DateOnly completedOn, string userId = TestApi.UserId)
    {
        var chore = new Chore
        {
            UserId = userId,
            Name = "Clean bedsheets",
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            Completions = [new ChoreCompletion { CompletedOn = completedOn }]
        };

        await using var dbContext = _testApi.Database.CreateDbContext();
        dbContext.Chores.Add(chore);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return chore.Id;
    }

    private Task<HttpResponseMessage> CompleteChore(Guid choreId, DateOnly completedOn)
    {
        return PostCompletion(choreId, $$"""{ "completedOn": "{{completedOn:yyyy-MM-dd}}" }""");
    }

    private async Task<HttpResponseMessage> PostCompletion(Guid choreId, string completionJson)
    {
        var client = _testApi.CreateLoggedInClient();
        var content = new StringContent(completionJson, Encoding.UTF8, "application/json");
        return await client.PostAsync(
            $"/api/chores/{choreId}/completions",
            content,
            TestContext.Current.CancellationToken);
    }

    private static async Task<ChoreResponse> ReadChore(HttpResponseMessage response)
    {
        var chore = await response.Content.ReadFromJsonAsync<ChoreResponse>(
            TestApi.JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(chore);
        return chore;
    }

    private static async Task AssertProblem(HttpResponseMessage response, string expectedDetail)
    {
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal(expectedDetail, problem?.Detail);
    }

    private async Task<int> CountCompletions(Guid choreId)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        return await dbContext.ChoreCompletions.CountAsync(
            completion => completion.ChoreId == choreId,
            TestContext.Current.CancellationToken);
    }
}
