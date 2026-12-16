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
        : Results.Problem(statusCode: 404, title: "Short link not found"));

app.Run();

public partial class Program;
