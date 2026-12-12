# Expiring links

`POST /urls` accepts an optional ISO-8601 `expiresAt` timestamp. It must be in
the future. Omitting it keeps the existing permanent-link behaviour.

Redirects return **302** before expiry, **410 Gone** at or after expiry, and
**404** for unknown codes. Expired records remain stored so an expired code cannot
silently become someone else's link. No cleanup job is included in this change.

Expiry metadata lives in a separate table; existing ShortenedUrls rows remain
readable without a destructive migration. Back up the database before rollout.
The injected TimeProvider allows deterministic boundary tests without sleeping.
