using Microsoft.Data.Sqlite;
using Northgate.Application.Policies.Issuance;
using Northgate.Application.Policies.Persistence;
using Northgate.Domain.Policies;
using Northgate.Infrastructure.Persistence.Sqlite;

namespace Northgate.Infrastructure.Policies.Persistence;

internal sealed class SqlitePolicyRepository(SqliteConnection connection, SqliteTransaction transaction) : IPolicyRepository
{
    public void Add(Policy policy)
    {
        var state = policy.Snapshot;
        try
        {
            SqliteCommands.Execute(connection, transaction,
                "INSERT INTO Policies (id,quote_id,payload) VALUES ($id,$quote,$payload);",
                ("$id", state.Id.ToString()), ("$quote", state.QuoteId.ToString()),
                ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromDomain(policy))));
        }
        catch (SqliteException exception) when (exception.SqliteErrorCode == 19)
        {
            var existing = SqliteCommands.Scalar(connection, transaction,
                "SELECT id FROM Policies WHERE quote_id=$quote;", ("$quote", state.QuoteId.ToString()));
            if (existing is string id) throw new DuplicatePolicyException(Guid.Parse(id));
            throw;
        }
        foreach (var version in state.Versions)
            SqliteCommands.Execute(connection, transaction,
                "INSERT INTO PolicyVersions (policy_id,sequence,insured_value_cents,annual_premium_cents,payload) VALUES ($id,$sequence,$value,$premium,$payload);",
                ("$id", state.Id.ToString()), ("$sequence", version.Sequence),
                ("$value", checked((long)(version.InsuredValue.Amount * 100m))),
                ("$premium", checked((long)(version.AnnualPremium.Amount * 100m))),
                ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromVersion(version))));
        foreach (var movement in state.Movements)
            SqliteCommands.Execute(connection, transaction,
                "INSERT INTO PremiumMovements (id,policy_id,version_sequence,amount_cents,recorded_at,actor,reason,payload) VALUES ($id,$policy,$sequence,$amount,$now,$actor,$reason,$payload);",
                ("$id", movement.Id.ToString()), ("$policy", state.Id.ToString()), ("$sequence", movement.VersionSequence),
                ("$amount", checked((long)(movement.Amount.Amount * 100m))), ("$now", movement.RecordedAt.ToString("O")),
                ("$actor", movement.Actor), ("$reason", movement.Reason),
                ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromMovement(movement))));
    }
}
