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
    public async Task A_request_that_is_too_large_is_not_an_unexpected_error()
    {
        await using var api = CreateApiWithoutDatabase();
        // Only the real web server limits the size of a request.
        api.UseKestrel(port: 0);
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/chores")
        {
            Content = new ByteArrayContent(new byte[31_000_000])
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        // Waits for the answer before sending the content, so the server can refuse it.
        request.Headers.ExpectContinue = true;

        var response = await CreateLoggedInClient(api).SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task An_unexpected_error_returns_a_general_message_without_internal_details()
    {
        await using var api = CreateApiWithoutDatabase();

        var response = await CreateLoggedInClient(api).GetAsync(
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

    private static WebApplicationFactory<Program> CreateApiWithoutDatabase()
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            // Nothing listens on port 1, so every database call fails.
            builder.UseSetting("ConnectionStrings:ChorganizeDatabase", $"Host={DatabaseAddress};Port=1;Database=unreachable");
            TestKeycloak.UseInApi(builder);
        });
    }

    private static HttpClient CreateLoggedInClient(WebApplicationFactory<Program> api)
    {
        var client = api.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestKeycloak.CreateAccessToken("test-user"));
        return client;
    }
}
