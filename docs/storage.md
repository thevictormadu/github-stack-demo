# Storage lifecycle

Each HTTP request owns a SQLite connection and repository. Dependency injection
disposes the connection when the request ends; concurrent requests never use the
same SqliteConnection instance. The code column remains a database primary key.

Set `ConnectionStrings__Urls` to a writable database path. Back up the database
before schema changes. SQLite is intended for a single application instance with
a persistent local volume; a shared filesystem is not a multi-region storage plan.
