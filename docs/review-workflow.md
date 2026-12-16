# Release review workflow

Two independent stacks target main. Review each stack bottom-up; upper layers
compare against the preceding branch so diffs remain focused.

## Link lifecycle — stack #12

| PR | Branch | Review focus |
| --- | --- | --- |
| #6 | feat/link-validation | Destination rules, credentials, control characters and length boundaries |
| #7 | feat/sqlite-connection-isolation | Connection ownership, concurrent requests and native SQLite dependency |
| #8 | feat/link-expiration | Persistence compatibility, exact expiry boundary and retention policy |

Expiry remains draft until retention and maximum-lifetime requirements are agreed.

## Service operations — stack #13

| PR | Branch | Review focus |
| --- | --- | --- |
| #9 | ops/service-health | Storage failure must not fail liveness; readiness must not expose paths |
| #10 | ops/creation-rate-limits | Quota scope, trusted proxies, Retry-After and unaffected redirects |
| #11 | ops/container-delivery | Non-root runtime, persistence, smoke checks and rollout documentation |

Container delivery remains draft until the storage stack and public-access controls
are integrated. No PR is configured to merge automatically.

## Review in ProStacked

1. Open this checkout in Rider and refresh ProStacked. Both stacks and all six PRs
   should appear. Open a stack to inspect its layers, status, line counts and checks.
2. Open PR #8 to compare expiry code with its deterministic HTTP regression test.
   Use commit selection and file navigation to move between the implementation and test.
3. Select multiple lines in `SqliteUrlRepository.cs` and draft a comment or suggestion.
   Keep it private until ready to submit a review. A review of your own PR can use
   Comment; GitHub does not allow self-approval or requesting changes on your own PR.
4. Attach this guide as optional AI context. Ask Review with AI to check the entire
   PR against its acceptance criteria. Review and edit generated drafts before publishing.
5. For feedback analysis, use an actual published review comment. Analyze and Fix
   are separate actions; Fix modifies the local checkout, so inspect the working tree.
6. Open PR #11's checks to inspect build/test and container-smoke logs. Follow the
   README to exercise the HTTP API or run it with Compose.

## Acceptance criteria

- Existing links remain readable and preserve their destinations.
- Expiry returns 410 at the boundary, not before it; unknown codes return 404.
- Concurrent creation never shares a SqliteConnection instance after #7.
- Storage outages do not cause liveness failures.
- Creation throttling must not throttle redirects or health checks.
- Runtime database files, tokens and customer URLs must not enter source control.

The repository still uses its original remote name. New work uses feature and
operations names; historical branches and assets are retained separately.
