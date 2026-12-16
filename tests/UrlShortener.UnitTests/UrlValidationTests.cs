using UrlShortener.Api;

namespace UrlShortener.UnitTests;

public sealed class UrlValidationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("https://user:secret@example.com/path")]
    [InlineData("https://example.com/\r\nLocation: https://elsewhere.com")]
    [InlineData("javascript:alert(1)")]
    [InlineData("//example.com/path")]
    public void RejectsUnsafeDestinations(string? value) => Assert.False(UrlValidation.IsValid(value));

    [Fact]
    public void EnforcesLengthBoundary()
    {
        var value = "https://example.com/".PadRight(UrlValidation.MaximumLength, 'a');
        Assert.True(UrlValidation.IsValid(value));
        Assert.False(UrlValidation.IsValid(value + "a"));
    }

    [Theory]
    [InlineData("https://example.com/search?q=hello%20world#results")]
    [InlineData("http://localhost:8080/docs")]
    public void AcceptsHttpDestinations(string value) => Assert.True(UrlValidation.IsValid(value));
}
