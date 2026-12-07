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
        AppendHistory(policy, 0);
    }

    public Policy? GetForUpdate(Guid id) => Find(connection, transaction, id);

    internal static Policy? Find(SqliteConnection connection, SqliteTransaction transaction, Guid id)
    {
        var payload = SqliteCommands.Scalar(connection, transaction, "SELECT payload FROM Policies WHERE id=$id;", ("$id", id.ToString()));
        if (payload is not string text) return null;
        var document = PersistenceJson.Deserialize<PolicyDocument>(text);
        // History is read from the guarded append-only tables, not the mutable policy projection.
        var versions = SqliteCommands.Payloads(connection, transaction,
            "SELECT payload FROM PolicyVersions WHERE policy_id=$id ORDER BY sequence;", ("$id", id.ToString()))
            .Select(PersistenceJson.Deserialize<PolicyVersionDocument>).ToArray();
        var movements = SqliteCommands.Payloads(connection, transaction,
            "SELECT payload FROM PremiumMovements WHERE policy_id=$id ORDER BY version_sequence;", ("$id", id.ToString()))
            .Select(PersistenceJson.Deserialize<PremiumMovementDocument>).ToArray();
        return PolicyDocumentMapper.ToDomain(document with { Versions = versions, Movements = movements });
    }

    public void UpdateWithHistory(Policy policy, int previousVersion)
    {
        SqliteCommands.Execute(connection, transaction, "UPDATE Policies SET payload=$payload WHERE id=$id;",
            ("$id", policy.Snapshot.Id.ToString()), ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromDomain(policy))));
        AppendHistory(policy, previousVersion);
    }

    private void AppendHistory(Policy policy, int afterVersion)
    {
        var state = policy.Snapshot;
        foreach (var version in state.Versions.Where(value => value.Sequence > afterVersion))
            SqliteCommands.Execute(connection, transaction,
                "INSERT INTO PolicyVersions (policy_id,sequence,insured_value_cents,annual_premium_cents,payload) VALUES ($id,$sequence,$value,$premium,$payload);",
                ("$id", state.Id.ToString()), ("$sequence", version.Sequence),
                ("$value", checked((long)(version.InsuredValue.Amount * 100m))),
                ("$premium", checked((long)(version.AnnualPremium.Amount * 100m))),
                ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromVersion(version))));
        foreach (var movement in state.Movements.Where(value => value.VersionSequence > afterVersion))
            SqliteCommands.Execute(connection, transaction,
                "INSERT INTO PremiumMovements (id,policy_id,version_sequence,amount_cents,recorded_at,actor,reason,payload) VALUES ($id,$policy,$sequence,$amount,$now,$actor,$reason,$payload);",
                ("$id", movement.Id.ToString()), ("$policy", state.Id.ToString()), ("$sequence", movement.VersionSequence),
                ("$amount", checked((long)(movement.Amount.Amount * 100m))), ("$now", movement.RecordedAt.ToString("O")),
                ("$actor", movement.Actor), ("$reason", movement.Reason),
                ("$payload", PersistenceJson.Serialize(PolicyDocumentMapper.FromMovement(movement))));
    }
}
