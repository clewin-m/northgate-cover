using Northgate.Application.Policies.Persistence;
using Northgate.Domain.Policies;
using Northgate.Infrastructure.Persistence.Sqlite;
namespace Northgate.Infrastructure.Policies.Persistence;
internal sealed class SqlitePolicyReader(SqliteConnectionFactory connections) : IPolicyReader
{
    public Policy? Find(Guid id)
    {
        using var connection = connections.Open();
        using var transaction = SqliteOperation.Run(() => connection.BeginTransaction(deferred: true));
        return SqlitePolicyRepository.Find(connection, transaction, id);
    }
}
