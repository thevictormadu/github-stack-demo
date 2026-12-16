using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UrlShortener.Api;

namespace UrlShortener.IntegrationTests;

public sealed class LinkExpirationTests
{
    [Fact]
    public async Task Link_RedirectsBeforeExpiry_AndReturnsGoneAtBoundary()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var clock = new AdjustableClock();
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<SqliteConnection>();
                services.RemoveAll<TimeProvider>();
                services.AddSingleton(connection);
                services.AddSingleton<TimeProvider>(clock);
            }));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var expiry = clock.GetUtcNow().AddHours(1);
        var created = await client.PostAsJsonAsync("/urls", new { url = "https://example.com/offer", expiresAt = expiry });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var link = await created.Content.ReadFromJsonAsync<ShortenedUrl>();
        Assert.Equal(expiry, link!.ExpiresAt);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync($"/{link.Code}")).StatusCode);
        clock.Now = expiry;
        Assert.Equal(HttpStatusCode.Gone, (await client.GetAsync($"/{link.Code}")).StatusCode);
        var invalid = await client.PostAsJsonAsync("/urls", new { url = "https://example.com/offer", expiresAt = expiry });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    private sealed class AdjustableClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
