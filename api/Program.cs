using System.Text.Json.Serialization;
using Chorganize.Api.Chores;
using Chorganize.Api.Database;
using Chorganize.Api.Errors;
using Chorganize.Api.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ChorganizeDatabase");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string 'ChorganizeDatabase' is missing.");
}

var keycloakAuthority = builder.Configuration["Keycloak:Authority"];
if (string.IsNullOrWhiteSpace(keycloakAuthority))
{
    throw new InvalidOperationException("The setting 'Keycloak:Authority' is missing.");
}

builder.Services.AddDbContext<ChorganizeDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<ChoreService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = keycloakAuthority;
        options.Audience = "chorganize-api";
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.MapInboundClaims = false;
    });

// Every endpoint requires login, unless it explicitly allows anonymous calls.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var enumAsTextConverter = new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false);
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(enumAsTextConverter));
// The OpenAPI document doesn't use the controllers' JSON settings, so it needs the converter too.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(enumAsTextConverter));
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

app.MapControllers();

app.Run();
