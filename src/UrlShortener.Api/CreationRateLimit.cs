using System.Globalization;
using System.Threading.RateLimiting;

namespace UrlShortener.Api;

public static class CreationRateLimit
{
    public const string Policy = "link-creation";

    public static IServiceCollection AddCreationRateLimit(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            var permits = configuration.GetValue<int?>("RateLimiting:CreationPermits") ?? 120;
            var seconds = configuration.GetValue<int?>("RateLimiting:WindowSeconds") ?? 60;
            if (permits is < 1 or > 10000 || seconds is < 1 or > 3600)
                throw new InvalidOperationException("Rate limiting requires 1–10000 permits and a 1–3600 second window.");

            options.AddPolicy(Policy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permits,
                    Window = TimeSpan.FromSeconds(seconds),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
            options.OnRejected = async (context, token) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds)
                        .ToString(CultureInfo.InvariantCulture);
                await Results.Problem(statusCode: StatusCodes.Status429TooManyRequests,
                    title: "Link creation limit reached", detail: "Retry after the indicated interval.")
                    .ExecuteAsync(context.HttpContext);
            };
        });
        return services;
    }
}
