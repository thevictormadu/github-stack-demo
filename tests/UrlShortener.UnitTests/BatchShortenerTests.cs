using UrlShortener.Api;

namespace UrlShortener.UnitTests;

public sealed class BatchShortenerTests
{
    private readonly BatchShortener _batch = new(new UrlShortenerService(new InMemoryUrlRepository()));

    [Fact]
    public void MixedInput_PreservesRowNumbersAndReportsErrors()
    {
        var items = _batch.Create(["https://example.com", "bad", "https://example.com/help"]);
        Assert.Equal(new[] { 0, 1, 2 }, items.Select(x => x.Index));
        Assert.NotNull(items[0].Link);
        Assert.Equal(UrlValidation.ErrorMessage, items[1].Error);
        Assert.NotNull(items[2].Link);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(26)]
    public void RejectsOutOfRangeBatches(int count)
    {
        var urls = Enumerable.Range(0, count).Select(i => $"https://example.com/{i}").ToArray();
        Assert.Throws<ArgumentException>(() => _batch.Create(urls));
    }
}
