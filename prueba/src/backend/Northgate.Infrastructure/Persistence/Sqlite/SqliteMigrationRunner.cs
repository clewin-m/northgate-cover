using System.Reflection;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal sealed class SqliteMigrationRunner(SqliteConnectionFactory connections)
{
    public void Run()
    {
        using var connection = connections.Open();
        using var transaction = connection.BeginTransaction(deferred: false);
        SqliteCommands.Execute(connection, transaction,
            "CREATE TABLE IF NOT EXISTS SchemaMigrations (version INTEGER PRIMARY KEY, applied_at TEXT NOT NULL);");
        var assembly = Assembly.GetExecutingAssembly();
        var scripts = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".Migrations.", StringComparison.Ordinal) && name.EndsWith(".sql", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);
        foreach (var script in scripts)
        {
            var fileName = script.Split(".Migrations.")[1];
            var version = int.Parse(fileName.Split('_')[0], System.Globalization.CultureInfo.InvariantCulture);
            var count = Convert.ToInt64(SqliteCommands.Scalar(connection, transaction,
                "SELECT COUNT(*) FROM SchemaMigrations WHERE version=$version;", ("$version", version)));
            if (count != 0) continue;
            using var stream = assembly.GetManifestResourceStream(script)!;
            using var reader = new StreamReader(stream);
            SqliteCommands.Execute(connection, transaction, reader.ReadToEnd());
            SqliteCommands.Execute(connection, transaction, "INSERT INTO SchemaMigrations VALUES ($version,$now);",
                ("$version", version), ("$now", DateTime.UtcNow.ToString("O")));
        }
        transaction.Commit();
    }
}
