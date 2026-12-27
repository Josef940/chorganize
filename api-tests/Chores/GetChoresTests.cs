using System.Net.Http.Json;
using Chorganize.Api.Chores;
using Chorganize.Api.Database.Entities;
using Chorganize.Api.Database.EntityEnums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chorganize.Api.Tests.Chores;

public class GetChoresTests : IClassFixture<TestApi>, IAsyncLifetime
{
    private readonly TestApi _testApi;

    public GetChoresTests(TestApi testApi)
    {
        _testApi = testApi;
    }

    public async ValueTask InitializeAsync()
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        await dbContext.Chores.ExecuteDeleteAsync(TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task The_list_is_empty_when_there_are_no_chores()
    {
        var chores = await GetChores();

        Assert.Empty(chores);
    }

    [Fact]
    public async Task The_due_date_is_based_on_the_latest_completion()
    {
        var chore = CreateChore("Clean bedsheets", new DateOnly(2026, 12, 20), new DateOnly(2026, 11, 1));
        await SaveChores(chore);

        var chores = await GetChores();

        var expectedChore = new ChoreResponse
        {
            Id = chore.Id,
            Name = "Clean bedsheets",
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            LastCompletedOn = new DateOnly(2026, 12, 20),
            DueOn = new DateOnly(2027, 1, 10)
        };
        Assert.Equal(expectedChore, Assert.Single(chores));
    }

    [Fact]
    public async Task Chores_that_are_due_first_come_first()
    {
        await SaveChores(
            CreateChore("Due last", new DateOnly(2026, 12, 20)),
            CreateChore("B due first", new DateOnly(2026, 12, 1)),
            CreateChore("A due first", new DateOnly(2026, 12, 1)),
            CreateChore("Never completed"));

        var chores = await GetChores();

        Assert.Equal(
            ["Never completed", "A due first", "B due first", "Due last"],
            chores.Select(chore => chore.Name));
    }

    [Fact]
    public async Task The_list_has_at_most_200_chores()
    {
        var savedChores = Enumerable.Range(1, 201).Select(number => CreateChore($"Chore {number}")).ToArray();
        await SaveChores(savedChores);

        var chores = await GetChores();

        Assert.Equal(200, chores.Count);
    }

    [Fact]
    public async Task Chores_of_other_users_are_not_listed()
    {
        var someoneElsesChore = CreateChore("Someone else's chore");
        someoneElsesChore.UserId = "another-user";
        await SaveChores(someoneElsesChore, CreateChore("My chore"));

        var chores = await GetChores();

        Assert.Equal("My chore", Assert.Single(chores).Name);
    }

    private static Chore CreateChore(string name, params DateOnly[] completionDates)
    {
        return new Chore
        {
            UserId = TestApi.UserId,
            Name = name,
            IntervalCount = 3,
            IntervalUnit = IntervalUnit.Weeks,
            Completions = completionDates.Select(date => new ChoreCompletion { CompletedOn = date }).ToList()
        };
    }

    private async Task SaveChores(params Chore[] chores)
    {
        await using var dbContext = _testApi.Database.CreateDbContext();
        dbContext.Chores.AddRange(chores);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    private async Task<List<ChoreResponse>> GetChores()
    {
        var client = _testApi.CreateLoggedInClient();
        var chores = await client.GetFromJsonAsync<List<ChoreResponse>>(
            "/api/chores",
            TestApi.JsonOptions,
            TestContext.Current.CancellationToken);
        Assert.NotNull(chores);
        return chores;
    }
}
