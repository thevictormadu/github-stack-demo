namespace UrlShortener.Api;

public sealed record BatchRequest(string[] Urls);
public sealed record BatchItem(int Index, ShortenedUrl? Link, string? Error);

public sealed class BatchShortener(UrlShortenerService shortener)
{
    public const int Limit = 25;

    public IReadOnlyList<BatchItem> Create(string[] urls)
    {
        if (urls is null || urls.Length is 0 or > Limit)
            throw new ArgumentException($"Supply between 1 and {Limit} destinations.");

        var items = new List<BatchItem>();
        foreach (var url in urls.Distinct())
        {
            var index = items.Count;
            items.Add(UrlValidation.IsValid(url)
                ? new BatchItem(index, shortener.Shorten(url), null)
                : new BatchItem(index, null, UrlValidation.ErrorMessage));
        }
        return items;
    }
}
