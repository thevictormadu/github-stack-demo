using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Data.Sqlite;
using UrlShortener.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(_ =>
{
    var connection = new SqliteConnection(
        builder.Configuration.GetConnectionString("Urls") ?? "Data Source=urls.db");
    connection.Open();
    return connection;
});
builder.Services.AddSingleton<IUrlRepository, SqliteUrlRepository>();
builder.Services.AddSingleton<UrlShortenerService>();

builder.Services.AddHealthChecks().AddCheck<StorageHealthCheck>("storage", tags: ["ready"]);

builder.Services.AddCreationRateLimit(builder.Configuration);

var app = builder.Build();
app.UseRouting();
app.UseRateLimiter();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.MapGet("/", () => "URL Shortener API");

app.MapPost("/urls", (CreateShortUrlRequest request, UrlShortenerService shortener) =>
{
    try
    {
        var shortenedUrl = shortener.Shorten(request.Url);
        return Results.Created($"/{shortenedUrl.Code}", shortenedUrl);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
}).RequireRateLimiting(CreationRateLimit.Policy);

app.MapGet("/{code}", (string code, IUrlRepository repository) =>
    repository.Find(code) is { } shortenedUrl
        ? Results.Redirect(shortenedUrl.OriginalUrl)
        : Results.NotFound());

app.Run();

public partial class Program;
