using System.Text.Json;
using System.Text.Json.Serialization;
using Daily.Api;
using Daily.Application;
using Daily.Domain;
using Daily.Infrastructure;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddDomain();
builder.Services.AddApi();
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower)));

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", async (IConfiguration configuration, CancellationToken token) =>
{
    var connectionString = configuration.GetConnectionString("DefaultConnection");

    try
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(token);
        await using var command = new NpgsqlCommand("select 1", connection);
        await command.ExecuteScalarAsync(token);

        return Results.Ok(new { status = "ok", database = "up" });
    }
    catch (Exception exception)
    {
        return Results.Json(
            new { status = "degraded", database = "down", error = exception.GetType().Name },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();
