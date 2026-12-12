using Microsoft.Data.Sqlite;
using UrlShortener.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped(_ =>
{
    var connection = new SqliteConnection(
        builder.Configuration.GetConnectionString("Urls") ?? "Data Source=urls.db");
    connection.Open();
    return connection;
});
builder.Services.AddScoped<IUrlRepository, SqliteUrlRepository>();
builder.Services.AddScoped<UrlShortenerService>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapGet("/", () => "URL Shortener API");

app.MapPost("/urls", (CreateShortUrlRequest request, UrlShortenerService shortener) =>
{
    try
    {
        var shortenedUrl = shortener.Shorten(request.Url, request.ExpiresAt);
        return Results.Created($"/{shortenedUrl.Code}", shortenedUrl);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.MapGet("/{code}", (string code, IUrlRepository repository, TimeProvider clock) =>
{
    var link = repository.Find(code);
    if (link is null) return Results.NotFound();
    return link.IsExpired(clock.GetUtcNow())
        ? Results.StatusCode(StatusCodes.Status410Gone)
        : Results.Redirect(link.OriginalUrl);
});

app.Run();

public partial class Program;
