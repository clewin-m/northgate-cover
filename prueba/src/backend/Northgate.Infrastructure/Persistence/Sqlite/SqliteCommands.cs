using Microsoft.Data.Sqlite;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal static class SqliteCommands
{
    public static string[] Payloads(SqliteConnection connection, SqliteTransaction transaction,
        string sql, params (string Name, object Value)[] parameters) => SqliteOperation.Run(() =>
    {
        using var command = Create(connection, transaction, sql, parameters);
        using var reader = command.ExecuteReader();
        var rows = new List<string>();
        while (reader.Read()) rows.Add(reader.GetString(0));
        return rows.ToArray();
    });

    public static object? Scalar(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, params (string Name, object Value)[] parameters) => SqliteOperation.Run(() =>
    {
        using var command = Create(connection, transaction, sql, parameters);
        return command.ExecuteScalar();
    });

    public static void Execute(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, params (string Name, object Value)[] parameters) => SqliteOperation.Run(() =>
    {
        using var command = Create(connection, transaction, sql, parameters);
        return command.ExecuteNonQuery();
    });

    private static SqliteCommand Create(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, (string Name, object Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        return command;
    }
}
