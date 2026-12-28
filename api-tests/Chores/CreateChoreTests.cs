using System.Net;
using System.Net.Http.Json;
using Chorganize.Api.Chores;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Database.EntityEnums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chorganize.Api.Tests.Chores;

public class CreateChoreTests : IClassFixture<TestApi>
{
    private const string ChoreJson = """{ "name": "Water plants", "intervalCount": 5, "intervalUnit": "Days" }""";

    private readonly TestApi _testApi;

    public CreateChoreTests(TestApi testApi)
    {
        _testApi = testApi;
    }

    [Fact]
    public async Task Creating_a_chore_saves_it_without_completions()
    {
        var response = await PostChore("""{ "name": "Water plants", "intervalCount": 5, "intervalUnit": "Days" }""");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdChore = await ReadChore(response);
        var expectedChore = new ChoreResponse
        {
            Id = createdChore.Id,
            Name = "Water plants",
            IntervalCount = 5,
            IntervalUnit = IntervalUnit.Days,
            LastCompletedOn = null,
            DueOn = null
        };
        Assert.Equal(expectedChore, createdChore);

        var savedChore = await GetSavedChore(createdChore.Id);
        Assert.Equal(TestApi.UserId, savedChore.UserId);
        Assert.Equal("Water plants", savedChore.Name);
        Assert.Equal(5, savedChore.IntervalCount);
        Assert.Equal(IntervalUnit.Days, savedChore.IntervalUnit);
        Assert.Empty(savedChore.Completions);
    }

    [Fact]
    public async Task The_last_completed_date_is_saved_as_the_first_completion()
    {
        var response = await PostChore(
            """{ "name": "Clean bedsheets", "intervalCount": 3, "intervalUnit": "Weeks", "lastCompletedOn": "2026-12-20" }""");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdChore = await ReadChore(response);
        Assert.Equal(new DateOnly(2026, 12, 20), createdChore.LastCompletedOn);
        Assert.Equal(new DateOnly(2027, 1, 10), createdChore.DueOn);

        var savedChore = await GetSavedChore(createdChore.Id);
        var completion = Assert.Single(savedChore.Completions);
        Assert.Equal(new DateOnly(2026, 12, 20), completion.CompletedOn);
    }

    [Theory]
    [InlineData("""{ "intervalCount": 3, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": " ", "intervalCount": 3, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean\u0000bedsheets", "intervalCount": 3, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean\nbedsheets", "intervalCount": 3, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalCount": 0, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalCount": 366, "intervalUnit": "Weeks" }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalCount": 3 }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalCount": 3, "intervalUnit": "Years" }""")]
    [InlineData("""{ "name": "Clean bedsheets", "intervalCount": 3, "intervalUnit": 1 }""")]
    public async Task Invalid_input_is_rejected(string invalidChoreJson)
    {
        var response = await PostChore(invalidChoreJson);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData(100, HttpStatusCode.Created)]
    [InlineData(101, HttpStatusCode.BadRequest)]
    public async Task A_name_can_have_at_most_100_characters(int nameLength, HttpStatusCode expectedStatusCode)
    {
        var name = new string('a', nameLength);

        var response = await PostChore($$"""{ "name": "{{name}}", "intervalCount": 3, "intervalUnit": "Weeks" }""");

        Assert.Equal(expectedStatusCode, response.StatusCode);
    }

    [Theory]
    [InlineData(1, HttpStatusCode.Created)]
    [InlineData(2, HttpStatusCode.BadRequest)]
    public async Task The_last_completed_date_can_be_at_most_one_day_ahead_of_utc(
        int daysAheadOfUtc,
        HttpStatusCode expectedStatusCode)
    {
        var lastCompletedOn = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(daysAheadOfUtc);

        var response = await PostChore(
            $$"""{ "name": "Clean bedsheets", "intervalCount": 3, "intervalUnit": "Weeks", "lastCompletedOn": "{{lastCompletedOn:yyyy-MM-dd}}" }""");

        Assert.Equal(expectedStatusCode, response.StatusCode);
    }

    [Fact]
    public async Task A_user_can_have_at_most_200_chores()
    {
        const string userId = "user-with-many-chores";
        await SaveChores(userId, 199);

        var responseForLastChore = await PostChore(ChoreJson, userId);
        var responseForOneTooMany = await PostChore(ChoreJson, userId);

        Assert.Equal(HttpStatusCode.Created, responseForLastChore.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, responseForOneTooMany.StatusCode);
        var problem = await responseForOneTooMany.Content.ReadFromJsonAsync<ProblemDetails>(
            TestContext.Current.CancellationToken);
        Assert.Equal("You can't have more than 200 chores.", problem?.Detail);
        Assert.Equal(200, await CountChores(userId));
    }

    [Fact]
    public async Task Chores_of_other_users_do_not_count_towards_the_limit()
    {
        await SaveChores("another-user-with-many-chores", 200);

        var response = await PostChore(ChoreJson, "user-without-chores");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task SaveChores(string userId, int count)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        for (var number = 1; number <= count; number++)
        {
            dbContext.Chores.Add(new Chore
            {
                UserId = userId,
                Name = $"Chore {number}",
                IntervalCount = 1,
                IntervalUnit = IntervalUnit.Weeks
            });
        }

        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    private async Task<int> CountChores(string userId)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        return await dbContext.Chores.CountAsync(
            chore => chore.UserId == userId,
            TestContext.Current.CancellationToken);
    }

    private async Task<HttpResponseMessage> PostChore(string choreJson, string userId = TestApi.UserId)
    {
        var client = _testApi.CreateLoggedInClient(userId);
        var content = new StringContent(choreJson, System.Text.Encoding.UTF8, "application/json");
        return await client.PostAsync("/api/chores", content, TestContext.Current.CancellationToken);
    }

    private static async Task<ChoreResponse> ReadChore(HttpResponseMessage response)
    {
        var chore = await response.Content.ReadFromJsonAsync<ChoreResponse>(
            TestApi.JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(chore);
        return chore;
    }

    private async Task<Chore> GetSavedChore(Guid choreId)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        return await dbContext.Chores
            .Include(chore => chore.Completions)
            .SingleAsync(chore => chore.Id == choreId, TestContext.Current.CancellationToken);
    }
}
