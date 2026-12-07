using Microsoft.Data.Sqlite;
using Northgate.Application.Policies.Issuance;
using Northgate.Infrastructure.Persistence.Sqlite;
namespace Northgate.Infrastructure.Policies.Issuance;
internal sealed class SqlitePolicyNumberGenerator(SqliteConnection connection, SqliteTransaction transaction) : IPolicyNumberGenerator
{
    public string Next()
    {
        SqliteCommands.Execute(connection, transaction, "UPDATE PolicyNumberCounters SET value=value+1 WHERE name='policy';");
        var value = Convert.ToInt64(SqliteCommands.Scalar(connection, transaction, "SELECT value FROM PolicyNumberCounters WHERE name='policy';"));
        return $"NC-{value:D8}";
    }
}
