using System.Text.Json.Serialization;
using Chorganize.Api.Chores;
using Chorganize.Api.Database;
using Chorganize.Api.Errors;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ChorganizeDatabase");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("The connection string 'ChorganizeDatabase' is missing.");
}

builder.Services.AddDbContext<ChorganizeDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<ChoreService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();

var enumAsTextConverter = new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false);
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(enumAsTextConverter));
// The OpenAPI document doesn't use the controllers' JSON settings, so it needs the converter too.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(enumAsTextConverter));
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
