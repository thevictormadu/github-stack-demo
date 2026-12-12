using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace UrlShortener.IntegrationTests;

public sealed class HealthEndpointTests
{
    [Theory]
    [InlineData("/health/live", true, HttpStatusCode.OK)]
    [InlineData("/health/ready", true, HttpStatusCode.OK)]
    [InlineData("/health/live", false, HttpStatusCode.OK)]
    [InlineData("/health/ready", false, HttpStatusCode.ServiceUnavailable)]
    public async Task ProbesSeparateProcessHealthFromStorage(string route, bool storageAvailable, HttpStatusCode expected)
    {
        var missingDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "urls.db");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Urls"] = storageAvailable ? "Data Source=:memory:" : $"Data Source={missingDirectory}"
                })));
        using var client = factory.CreateClient();
        var response = await client.GetAsync(route);
        Assert.Equal(expected, response.StatusCode);
        Assert.DoesNotContain(missingDirectory, await response.Content.ReadAsStringAsync());
    }
}
