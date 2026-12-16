using Microsoft.Data.Sqlite;

namespace UrlShortener.Api;

// Connections belong to one request. SQLite connection instances are not thread-safe.
public sealed class SqliteUrlRepository : IUrlRepository
{
    private readonly SqliteConnection _connection;

    public SqliteUrlRepository(SqliteConnection connection)
    {
        _connection = connection;
        using var command = _connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS ShortenedUrls (
                Code TEXT PRIMARY KEY,
                OriginalUrl TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS LinkExpirations (
                Code TEXT PRIMARY KEY REFERENCES ShortenedUrls(Code),
                ExpiresAt TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    public void Add(ShortenedUrl shortenedUrl)
    {
        using var transaction = _connection.BeginTransaction();
        using var command = _connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO ShortenedUrls (Code, OriginalUrl) VALUES ($code, $url);";
        command.Parameters.AddWithValue("$code", shortenedUrl.Code);
        command.Parameters.AddWithValue("$url", shortenedUrl.OriginalUrl);
        command.ExecuteNonQuery();
        if (shortenedUrl.ExpiresAt is { } expiry)
        {
            command.CommandText = "INSERT INTO LinkExpirations (Code, ExpiresAt) VALUES ($code, $expiry);";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$code", shortenedUrl.Code);
            command.Parameters.AddWithValue("$expiry", expiry.ToString("O"));
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public ShortenedUrl? Find(string code)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "SELECT u.Code, u.OriginalUrl, e.ExpiresAt FROM ShortenedUrls u LEFT JOIN LinkExpirations e ON e.Code = u.Code WHERE u.Code = $code;";
        command.Parameters.AddWithValue("$code", code);
        using var reader = command.ExecuteReader();
        return reader.Read() ? new ShortenedUrl(reader.GetString(0), reader.GetString(1),
            reader.IsDBNull(2) ? null : DateTimeOffset.Parse(reader.GetString(2), System.Globalization.CultureInfo.InvariantCulture)) : null;
    }
}
