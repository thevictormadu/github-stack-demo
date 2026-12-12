# Operations runbook

## Configuration

| Environment variable | Default | Meaning |
| --- | --- | --- |
| ConnectionStrings__Urls | Data Source=urls.db | Persistent SQLite database |
| RateLimiting__CreationPermits | 120 | Per-IP creation requests per window |
| RateLimiting__WindowSeconds | 60 | Window length in seconds |
| ASPNETCORE_HTTP_PORTS | 8080 in container | Listening port |

## Rollout checks

1. Take a consistent backup using SQLite's backup API or stop writes before copying.
2. Start one instance with a writable persistent volume, behind TLS termination.
3. Confirm live and ready probes; create a link and verify its Location header.
4. Restart the instance and confirm the same code still redirects.
5. Monitor 5xx responses, disk capacity, readiness duration and 429 rates.

## Storage incident

A failed readiness probe removes traffic; it should not trigger a liveness restart.
Check filesystem permissions and capacity, then inspect SQLite integrity offline.
Restore a verified backup to a new volume and validate redirects before routing traffic.
Do not log destination URLs: query strings can contain customer data or credentials.

## Boundaries

The current operations stack inherits the baseline shared request connection;
merge the separately reviewed connection-isolation change before production use.
SQLite is a single-instance store here. Rate limits are local to each process.
No deployment credentials, public hosting, automatic merges or releases are configured.
