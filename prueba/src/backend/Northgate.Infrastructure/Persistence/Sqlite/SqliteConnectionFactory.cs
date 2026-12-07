using Microsoft.Data.Sqlite;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal sealed class SqliteConnectionFactory
{
    private readonly string connectionString;

    public SqliteConnectionFactory(SqliteDatabaseOptions options)
    {
        var path = Path.GetFullPath(options.Path);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true,
            DefaultTimeout = 10
        }.ToString();
    }

    public SqliteConnection Open() => SqliteOperation.Run(() =>
    {
        var connection = new SqliteConnection(connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    });
}
