using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using UrlShortener.Api;

namespace UrlShortener.IntegrationTests;

public sealed class ConcurrentRequestsTests
{
    [Fact]
    public async Task ConcurrentCreation_PreservesEveryDestination()
    {
        var path = Path.Combine(Path.GetTempPath(), $"urls-{Guid.NewGuid():N}.db");
        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
                builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                    new Dictionary<string, string?> { ["ConnectionStrings:Urls"] = $"Data Source={path};Pooling=False" })));
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var links = await Task.WhenAll(Enumerable.Range(0, 16).Select(async index =>
            {
                var destination = $"https://example.com/articles/{index}";
                var response = await client.PostAsJsonAsync("/urls", new { url = destination });
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                var link = await response.Content.ReadFromJsonAsync<ShortenedUrl>();
                var redirect = await client.GetAsync($"/{link!.Code}");
                Assert.Equal(destination, redirect.Headers.Location!.ToString());
                return link.Code;
            }));
            Assert.Equal(16, links.Distinct().Count());
        }
        finally { File.Delete(path); }
    }
}
