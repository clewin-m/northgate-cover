using Microsoft.Data.Sqlite;
using Northgate.Application.Persistence;
using Northgate.Application.Policies.Issuance;
using Northgate.Application.Policies.Persistence;
using Northgate.Application.Quotes.Persistence;
using Northgate.Application.Quotes.Review;
using Northgate.Infrastructure.Policies.Issuance;
using Northgate.Infrastructure.Policies.Persistence;
using Northgate.Infrastructure.Quotes.Persistence;
using Northgate.Infrastructure.Quotes.Review;

namespace Northgate.Infrastructure.Persistence.Sqlite;

internal sealed class SqliteUnitOfWork : IInsuranceUnitOfWork
{
    private readonly SqliteConnection connection;
    private readonly SqliteTransaction transaction;
    public IQuoteRepository Quotes { get; }
    public IReviewDecisionRepository Reviews { get; }
    public IPolicyRepository Policies { get; }
    public IPolicyNumberGenerator PolicyNumbers { get; }

    public SqliteUnitOfWork(SqliteConnectionFactory connections)
    {
        connection = connections.Open();
        try { transaction = SqliteOperation.Run(() => connection.BeginTransaction(deferred: false)); }
        catch { connection.Dispose(); throw; }
        Quotes = new SqliteQuoteRepository(connection, transaction);
        Reviews = new SqliteReviewDecisionRepository(connection, transaction);
        Policies = new SqlitePolicyRepository(connection, transaction);
        PolicyNumbers = new SqlitePolicyNumberGenerator(connection, transaction);
    }

    public void Commit() => SqliteOperation.Run(() => { transaction.Commit(); return true; });
    public void Dispose() { transaction.Dispose(); connection.Dispose(); }
}
