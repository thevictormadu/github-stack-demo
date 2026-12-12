# Link creation limits

`POST /urls` allows 120 requests per remote IP per minute by default. Excess
requests receive 429 Problem Details and a Retry-After header; no requests queue.
Redirects and health probes are outside this policy.

Configure `RateLimiting__CreationPermits` (1–10000) and
`RateLimiting__WindowSeconds` (1–3600). Invalid settings stop startup.
Limits are per process and reset on restart. This is traffic shaping, not
identity-based quota enforcement or a distributed abuse-prevention service.

Behind a reverse proxy, configure trusted forwarded headers before using
client-IP partitioning. We intentionally do not trust arbitrary X-Forwarded-For
headers: until configured, clients behind one proxy share its quota. Prefer
edge quotas for multi-instance deployments and bound public access there.
