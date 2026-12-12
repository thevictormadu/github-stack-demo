using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UrlShortener.Api;

namespace UrlShortener.IntegrationTests;

public sealed class CreationRateLimitTests
{
    [Fact]
    public async Task ExcessCreationReturnsRetryAfter_WithoutBlockingRedirectsOrHealth()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["RateLimiting:CreationPermits"] = "2", ["RateLimiting:WindowSeconds"] = "60" }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IUrlRepository>();
                services.AddSingleton<IUrlRepository, InMemoryUrlRepository>();
            });
        });
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var first = await client.PostAsJsonAsync("/urls", new { url = "https://example.com/product" });
        var link = await first.Content.ReadFromJsonAsync<ShortenedUrl>();
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/urls", new { url = "https://example.com/pricing" })).StatusCode);
        var rejected = await client.PostAsJsonAsync("/urls", new { url = "https://example.com/docs" });
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.NotNull(rejected.Headers.RetryAfter);
        Assert.Equal("application/problem+json", rejected.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync($"/{link!.Code}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
    }
}
