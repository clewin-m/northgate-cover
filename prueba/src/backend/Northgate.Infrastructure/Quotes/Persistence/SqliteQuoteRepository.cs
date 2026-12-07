using Microsoft.Data.Sqlite;
using Northgate.Application.Quotes.Persistence;
using Northgate.Domain.Quotes;
using Northgate.Infrastructure.Persistence.Sqlite;

namespace Northgate.Infrastructure.Quotes.Persistence;

internal sealed class SqliteQuoteRepository(SqliteConnection connection, SqliteTransaction transaction) : IQuoteRepository
{
    public Quote? GetForUpdate(Guid id) => Find(connection, transaction, id);

    internal static Quote? Find(SqliteConnection connection, SqliteTransaction? transaction, Guid id)
    {
        var payload = SqliteCommands.Scalar(connection, transaction,
            "SELECT payload FROM Quotes WHERE id=$id;", ("$id", id.ToString()));
        return payload is string text ? QuoteDocumentMapper.ToDomain(PersistenceJson.Deserialize<QuoteDocument>(text)) : null;
    }

    public void Add(Quote quote)
    {
        var state = quote.Snapshot;
        SqliteCommands.Execute(connection, transaction,
            "INSERT INTO Quotes (id,insured_value_cents,annual_premium_cents,payload) VALUES ($id,$value,$premium,$payload);",
            ("$id", state.Id.ToString()), ("$value", checked((long)(state.InsuredValue.Amount * 100m))),
            ("$premium", checked((long)(state.AnnualPremium.Amount * 100m))),
            ("$payload", PersistenceJson.Serialize(QuoteDocumentMapper.FromDomain(quote))));
    }

    public void Update(Quote quote) => SqliteCommands.Execute(connection, transaction,
        "UPDATE Quotes SET payload=$payload WHERE id=$id;", ("$id", quote.Snapshot.Id.ToString()),
        ("$payload", PersistenceJson.Serialize(QuoteDocumentMapper.FromDomain(quote))));
}
