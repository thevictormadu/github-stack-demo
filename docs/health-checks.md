# Health checks

- `/health/live` checks that the process can serve a request. Storage outages do
  not fail liveness, avoiding restart loops during a database incident.
- `/health/ready` opens a dedicated connection and runs SQLite `quick_check`.
  Storage failures return 503 with a generic body, without connection strings.

Readiness checks readability and integrity, not disk capacity or write access.
Keep probes on an internal network. Start at a 30-second readiness interval;
measure the cost on representative database sizes before increasing frequency.
