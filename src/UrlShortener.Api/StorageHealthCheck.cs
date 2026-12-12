using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace UrlShortener.Api;

public sealed class StorageHealthCheck(IConfiguration configuration) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // Use a dedicated connection; probes must not compete for a request's connection.
            await using var connection = new SqliteConnection(
                configuration.GetConnectionString("Urls") ?? "Data Source=urls.db");
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA quick_check;";
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return string.Equals(result as string, "ok", StringComparison.OrdinalIgnoreCase)
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy("Storage integrity check failed.");
        }
        catch (SqliteException)
        {
            return HealthCheckResult.Unhealthy("Storage is unavailable.");
        }
    }
}
