# URL Shortener

A .NET 10 HTTP API for creating short links and redirecting visitors to their
original destinations. SQLite persists mappings across process restarts.

## Run locally

Install the .NET 10 SDK, then:

```sh
dotnet restore UrlShortener.sln
dotnet test UrlShortener.sln --configuration Release
dotnet run --project src/UrlShortener.Api --no-launch-profile --urls http://localhost:5080
```

Open `src/UrlShortener.Api/UrlShortener.http` in Rider to exercise the API.

```sh
curl -i http://localhost:5080/urls \
  -H 'Content-Type: application/json' \
  -d '{"url":"https://learn.microsoft.com/dotnet/core/introduction"}'
```

The response contains `code` and `originalUrl`. `GET /{code}` returns a 302
redirect; an unknown code returns 404. Invalid destinations return 400.

## Containers

```sh
docker compose up --build -d
curl -f http://localhost:5080/health/ready
docker compose down
```

The process runs as a non-root user. A named volume preserves the database;
`docker compose down -v` deletes it. The port binds only to localhost.

## Operational contract

| Capability | Contract |
| --- | --- |
| Liveness | `GET /health/live`, independent of storage |
| Readiness | `GET /health/ready`, SQLite readability/integrity |
| Creation limit | 120 requests per remote IP per minute, configurable |
| Rejected requests | HTTP 429 with Retry-After and Problem Details |
| Persistence | SQLite at `ConnectionStrings__Urls` |
| CI | Release build, unit/integration/HTTP tests, container smoke checks |

See [health checks](docs/health-checks.md), [request limits](docs/request-limits.md)
and the [operations runbook](docs/operations.md).

See the [release review workflow](docs/review-workflow.md) for the PR map and acceptance criteria.

## Delivery status

This branch proposes operational capabilities for review. Changes are not merged
into main. The separate link-lifecycle stack adds destination hardening,
request-scoped storage and optional expiration; those features are not bundled
into this branch yet.

Before public launch: integrate the storage work, add tenant authentication and
abuse controls, configure trusted proxies/TLS, and validate backup restoration.
This repository is a working service under development, not a claim of production certification.
