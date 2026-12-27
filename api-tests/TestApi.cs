using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chorganize.Api.Tests.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Chorganize.Api.Tests;

public class TestApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public const string UserId = "test-user";

    public TestDatabase Database { get; } = new TestDatabase();

    public async ValueTask InitializeAsync()
    {
        await Database.InitializeAsync();
    }

    public HttpClient CreateLoggedInClient(string userId = UserId)
    {
        return CreateClientWithToken(TestKeycloak.CreateAccessToken(userId));
    }

    public HttpClient CreateClientWithToken(string accessToken)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // User secrets are only loaded in Development, so the tests can't reach the real local database.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:ChorganizeDatabase", Database.ConnectionString);
        TestKeycloak.UseInApi(builder);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await Database.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
