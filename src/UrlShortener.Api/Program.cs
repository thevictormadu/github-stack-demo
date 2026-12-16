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

builder.Services.AddSingleton<BatchShortener>();

var app = builder.Build();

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
});

app.MapGet("/{code}", (string code, IUrlRepository repository) =>
    repository.Find(code) is { } shortenedUrl
        ? Results.Redirect(shortenedUrl.OriginalUrl)
        : Results.NotFound());

app.MapPost("/urls/batch", (BatchRequest request, BatchShortener batch) =>
{
    try
    {
        return Results.Ok(batch.Create(request.Urls));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.Run();

public partial class Program;
