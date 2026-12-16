using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UrlShortener.Api;

namespace UrlShortener.FunctionalTests;

public sealed class UrlApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public UrlApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task PostUrl_ValidUrl_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/urls", new { url = "https://example.com/article" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var shortenedUrl = await response.Content.ReadFromJsonAsync<ShortenedUrl>();
        Assert.NotNull(shortenedUrl);
        Assert.Equal("https://example.com/article", shortenedUrl.OriginalUrl);
    }

    [Fact]
    public async Task PostUrl_InvalidUrl_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/urls", new { url = "not-a-url" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetCode_AfterShortening_RedirectsToOriginalUrl()
    {
        const string originalUrl = "https://example.com/articles/github-stacks";
        var postResponse = await _client.PostAsJsonAsync("/urls", new { url = originalUrl });
        var shortenedUrl = await postResponse.Content.ReadFromJsonAsync<ShortenedUrl>();

        var redirectResponse = await _client.GetAsync($"/{shortenedUrl!.Code}");

        Assert.Equal(HttpStatusCode.Redirect, redirectResponse.StatusCode);
        Assert.Equal(originalUrl, redirectResponse.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Preview_ReportsDestinationWithoutFollowingRedirect()
    {
        const string url = "https://docs.example.com/start";
        var created = await _client.PostAsJsonAsync("/urls", new { url });
        var link = await created.Content.ReadFromJsonAsync<ShortenedUrl>();

        var preview = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>(
            $"/urls/{link!.Code}/preview");

        Assert.Equal("docs.example.com", preview.GetProperty("host").GetString());
        Assert.Equal(url, preview.GetProperty("destination").GetString());
    }

    [Fact]
    public async Task Preview_UnknownCode_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/urls/missing-link/preview");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("www.example.com", "example.com")]
    [InlineData("docs.example.com", "docs.example.com")]
    public async Task Preview_FormatsHostForCompactCards(string host, string expected)
    {
        var created = await _client.PostAsJsonAsync("/urls", new { url = $"https://{host}/start" });
        var link = await created.Content.ReadFromJsonAsync<ShortenedUrl>();
        var preview = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>(
            $"/urls/{link!.Code}/preview");

        Assert.Equal(host, preview.GetProperty("host").GetString());
        Assert.Equal(expected, preview.GetProperty("displayHost").GetString());
    }

    [Fact]
    public async Task Preview_UnknownCode_IsNotCached()
    {
        var response = await _client.GetAsync("/urls/missing-link/preview");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore == true,
            "A missing preview must send Cache-Control: no-store.");
    }
}
