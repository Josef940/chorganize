using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Testcontainers.Redis;
using Xunit;

namespace Chorganize.Bff.Tests;

public class TestBff : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string KeycloakLoginUrl = "https://keycloak.test/login";
    public const string KeycloakLogoutUrl = "https://keycloak.test/logout";

    // Longer than a cookie can be, so a test can tell whether the token ended up in the cookie.
    public static readonly string IdToken = new string('t', 10_000);

    private const string TestLoginPath = "/test-login";

    public const string WebAppPage = "The web app";
    public const string ReceivedCookiePath = "/received-cookie";

    private readonly WebApplication _webApp = CreateWebApp();
    private readonly RedisContainer _redisContainer = new RedisBuilder("redis:8").Build();

    public async ValueTask InitializeAsync()
    {
        await _redisContainer.StartAsync();
        await _webApp.StartAsync();
    }

    public HttpClient CreateBrowser()
    {
        return CreateBrowser(this);
    }

    public HttpClient CreateBrowserForAnotherNode()
    {
        var anotherNode = WithWebHostBuilder(_ => { });
        return CreateBrowser(anotherNode);
    }

    public async Task<string> LogInAndGetSetCookieHeader(HttpClient browser, CancellationToken cancellationToken)
    {
        var response = await browser.GetAsync(TestLoginPath, cancellationToken);
        return response.Headers.GetValues("Set-Cookie").Single();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Redis", _redisContainer.GetConnectionString());
        builder.UseSetting("ReverseProxy:Clusters:web:Destinations:test:Address", _webApp.Urls.Single());
        builder.UseSetting("Keycloak:Authority", "https://keycloak.test");
        builder.UseSetting("Keycloak:ClientSecret", "test-secret");

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IStartupFilter, TestLoginFilter>();
            services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.Configuration = new OpenIdConnectConfiguration
                {
                    AuthorizationEndpoint = KeycloakLoginUrl,
                    EndSessionEndpoint = KeycloakLogoutUrl
                };
            });
        });
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _webApp.DisposeAsync();
        await _redisContainer.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    // Stands in for the real web app, which the BFF forwards to.
    private static WebApplication CreateWebApp()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        var webApp = builder.Build();
        webApp.Map(ReceivedCookiePath, receivedCookie => receivedCookie.Run(httpContext =>
            httpContext.Response.WriteAsync(httpContext.Request.Headers.Cookie.ToString())));
        webApp.Run(httpContext => httpContext.Response.WriteAsync(WebAppPage));
        return webApp;
    }

    private static HttpClient CreateBrowser(WebApplicationFactory<Program> node)
    {
        return node.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost:7100"),
            AllowAutoRedirect = false,
            HandleCookies = false
        });
    }

    // Starts a session the way the BFF does after a login, without needing Keycloak and Google.
    private class TestLoginFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                app.Map(TestLoginPath, testLogin => testLogin.Run(LogIn));
                next(app);
            };
        }

        private static async Task LogIn(HttpContext httpContext)
        {
            var claims = new List<Claim>
            {
                new Claim("name", "Test User"),
                new Claim("email", "test.user@example.com")
            };
            var identity = new ClaimsIdentity(claims, "Test");

            var properties = new AuthenticationProperties();
            properties.StoreTokens([new AuthenticationToken { Name = "id_token", Value = IdToken }]);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                properties);
        }
    }
}
