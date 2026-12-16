# Destination policy

Short links accept absolute HTTP and HTTPS destinations up to 2,048 characters.
Embedded usernames and passwords, raw control characters, relative addresses and
non-web schemes are rejected before persistence. Queries and fragments are preserved.

The service redirects browsers; it never fetches destination content. This policy
is not an SSRF defence or a phishing classifier. Private-network destinations are
currently permitted for internal teams. Public deployments need abuse reporting,
tenant authentication and an explicit destination policy before launch.
