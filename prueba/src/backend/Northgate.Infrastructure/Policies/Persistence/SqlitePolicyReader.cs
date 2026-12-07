using Northgate.Application.Policies.Persistence;
using Northgate.Domain.Policies;
using Northgate.Infrastructure.Persistence.Sqlite;
namespace Northgate.Infrastructure.Policies.Persistence;
internal sealed class SqlitePolicyReader(SqliteConnectionFactory connections) : IPolicyReader
{
    public Policy? Find(Guid id)
    {
        using var connection = connections.Open();
        var payload = SqliteCommands.Scalar(connection, null, "SELECT payload FROM Policies WHERE id=$id;", ("$id", id.ToString()));
        return payload is string text ? PolicyDocumentMapper.ToDomain(PersistenceJson.Deserialize<PolicyDocument>(text)) : null;
    }
}
