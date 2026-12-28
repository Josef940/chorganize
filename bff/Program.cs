using Chorganize.Bff.Forwarding;
using Chorganize.Bff.Sessions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Scalar.AspNetCore;
using StackExchange.Redis;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

var keycloakClientSecret = builder.Configuration["Keycloak:ClientSecret"];
if (string.IsNullOrWhiteSpace(keycloakClientSecret))
{
    throw new InvalidOperationException("The setting 'Keycloak:ClientSecret' is missing.");
}

var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
if (string.IsNullOrWhiteSpace(redisConnectionString))
{
    throw new InvalidOperationException("The connection string 'Redis' is missing.");
}

var redis = await ConnectionMultiplexer.ConnectAsync(redisConnectionString);

builder.Services.AddControllers();
builder.Services.AddStackExchangeRedisCache(options =>
    options.ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(redis));
builder.Services.AddSingleton<ITicketStore, SessionStore>();
builder.Services.AddSingleton<TokenRefresher>();

// Every BFF node needs the same encryption keys to read cookies that another node created.
builder.Services.AddDataProtection()
    .SetApplicationName("chorganize-bff")
    .PersistKeysToStackExchangeRedis(redis, "cookie-encryption-keys");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Browsers only accept the __Host- prefix on secure cookies that belong to exactly this host.
        options.Cookie.Name = "__Host-chorganize";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;

        // The same as ssoSessionIdleTimeout in Keycloak, so both logins end after the same time without use.
        options.ExpireTimeSpan = TimeSpan.FromDays(14);

        // The default is a redirect to a login page, which doesn't work for calls made by the web app.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnValidatePrincipal = context =>
            context.HttpContext.RequestServices.GetRequiredService<TokenRefresher>().RefreshIfNeeded(context);
    })
    .AddOpenIdConnect(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.ClientId = "chorganize-bff";
        options.ClientSecret = keycloakClientSecret;
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.ResponseMode = OpenIdConnectResponseMode.Query;
        options.Scope.Add("email");
        options.MapInboundClaims = false;
        options.SaveTokens = true;
        options.Events = new LoginFailureEvents();
    });

// Without a session store, the tokens would be saved inside the cookie and sent to the browser.
builder.Services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
    .Configure<ITicketStore>((options, sessionStore) => options.SessionStore = sessionStore);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(context =>
    {
        if (context.Route.RouteId == "api")
        {
            context.RequestTransforms.Add(new AccessTokenTransform());
        }
    });

var app = builder.Build();

app.UseMiddleware<CsrfHeaderCheck>();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    // Serves scalar-configuration.js.
    app.MapStaticAssets();

    // Shows the API's own documentation, but sends the calls through the BFF, which adds the access token.
    app.MapScalarApiReference(options => options
        .AddServer("/")
        .WithDynamicBaseServerUrl()
        .WithJavaScriptConfiguration("scalar-configuration.js"));
}

app.MapControllers();
app.MapReverseProxy();

app.Run();
