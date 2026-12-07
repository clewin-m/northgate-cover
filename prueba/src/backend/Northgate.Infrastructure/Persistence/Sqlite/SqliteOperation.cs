using Microsoft.Data.Sqlite;
using Northgate.Application.Shared;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal static class SqliteOperation
{
    public static T Run<T>(Func<T> action)
    {
        try { return action(); }
        catch (SqliteException exception) when (exception.SqliteErrorCode is 5 or 6)
        {
            throw new PersistenceUnavailableException(true, exception);
        }
    }
}
