namespace UrlShortener.Api;

public sealed record CreateShortUrlRequest(string Url, DateTimeOffset? ExpiresAt = null);

public sealed record ShortenedUrl(string Code, string OriginalUrl, DateTimeOffset? ExpiresAt = null)
{
    public bool IsExpired(DateTimeOffset now) => ExpiresAt is { } expiry && expiry <= now;
}

public interface IUrlRepository
{
    void Add(ShortenedUrl shortenedUrl);
    ShortenedUrl? Find(string code);
}

public sealed class InMemoryUrlRepository : IUrlRepository
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, ShortenedUrl> _urls = [];

    public void Add(ShortenedUrl shortenedUrl) => AddUnique(shortenedUrl);

    private void AddUnique(ShortenedUrl shortenedUrl)
    {
        if (!_urls.TryAdd(shortenedUrl.Code, shortenedUrl))
            throw new InvalidOperationException("A link with this code already exists.");
    }

    public ShortenedUrl? Find(string code) => _urls.GetValueOrDefault(code);
}

public sealed class UrlShortenerService(IUrlRepository repository, TimeProvider? clock = null)
{
    public ShortenedUrl Shorten(string url, DateTimeOffset? expiresAt = null)
    {
        if (!UrlValidation.IsValid(url))
        {
            throw new ArgumentException(UrlValidation.ErrorMessage, nameof(url));
        }

        if (expiresAt is { } expiry && expiry <= (clock ?? TimeProvider.System).GetUtcNow())
            throw new ArgumentException("Expiry must be in the future.", nameof(expiresAt));

        string code;
        do
        {
            code = Guid.NewGuid().ToString("N")[..7];
        }
        while (repository.Find(code) is not null);

        var shortenedUrl = new ShortenedUrl(code, url, expiresAt);
        repository.Add(shortenedUrl);
        return shortenedUrl;
    }
}

public static class UrlValidation
{
    public const string ErrorMessage = "Enter an absolute URL using HTTP or HTTPS.";

    public const int MaximumLength = 2048;

    public static bool IsValid(string? url) =>
        !string.IsNullOrWhiteSpace(url) &&
        url.Length <= MaximumLength &&
        !url.Any(char.IsControl) &&
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
        !string.IsNullOrWhiteSpace(uri.Host) &&
        string.IsNullOrEmpty(uri.UserInfo);
}
