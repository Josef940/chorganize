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

    public TestDatabase Database { get; } = new TestDatabase();

    public async ValueTask InitializeAsync()
    {
        await Database.InitializeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // User secrets are only loaded in Development, so the tests can't reach the real local database.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:ChorganizeDatabase", Database.ConnectionString);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await Database.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
