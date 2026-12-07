using Microsoft.Data.Sqlite;
using Northgate.Application.Shared;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal sealed class SqliteHealthCheck(SqliteConnectionFactory connections) : IPersistenceHealthCheck
{
    public void Check()
    {
        try
        {
            using var connection = connections.Open();
            SqliteCommands.Scalar(connection, null, "SELECT COUNT(*) FROM SchemaMigrations;");
        }
        catch (SqliteException exception) { throw new PersistenceUnavailableException(false, exception); }
    }
}
