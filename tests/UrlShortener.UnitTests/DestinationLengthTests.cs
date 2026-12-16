using UrlShortener.Api;

namespace UrlShortener.UnitTests;

public sealed class DestinationLengthTests
{
    [Theory]
    [InlineData(2047, true)]
    [InlineData(2048, true)]
    [InlineData(2049, false)]
    public void SupportsDestinationsUpToTheDocumentedLimit(int length, bool accepted)
    {
        var url = "https://example.org/".PadRight(length, 'a');
        Assert.Equal(accepted, UrlValidation.IsValid(url));
    }
}
