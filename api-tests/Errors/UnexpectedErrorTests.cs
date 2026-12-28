using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Chorganize.Api.Tests.Errors;

public class UnexpectedErrorTests
{
    private const string DatabaseAddress = "127.0.0.1";

    [Fact]
    public async Task An_unexpected_error_returns_a_general_message_without_internal_details()
    {
        await using var apiWithoutDatabase = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            // Nothing listens on port 1, so every database call fails.
            builder.UseSetting("ConnectionStrings:ChorganizeDatabase", $"Host={DatabaseAddress};Port=1;Database=unreachable");
            TestKeycloak.UseInApi(builder);
        });

        var client = apiWithoutDatabase.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestKeycloak.CreateAccessToken("test-user"));

        var response = await client.GetAsync(
            "/api/chores",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var fields = JsonDocument.Parse(body).RootElement;
        Assert.Equal("Something went wrong. Please try again later.", fields.GetProperty("detail").GetString());
        Assert.DoesNotContain("exception", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(DatabaseAddress, body);
    }
}
