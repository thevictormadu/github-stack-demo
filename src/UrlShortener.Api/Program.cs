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
        : Results.NotFound());

app.MapGet("/urls/{code}/preview", (string code, HttpResponse response, IUrlRepository repository) =>
{
    var link = repository.Find(code);
    if (link is null)
        return Results.NotFound();

    response.Headers.CacheControl = "private, max-age=60";
    var destination = new Uri(link.OriginalUrl);
    return Results.Ok(new
    {
        link.Code,
        host = destination.Host,
        displayHost = destination.Host.Replace("www.", ""),
        destination = destination.GetLeftPart(UriPartial.Path)
    });
});

app.Run();

public partial class Program;
