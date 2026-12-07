using Microsoft.Data.Sqlite;
using Northgate.Application.Quotes.Review;
using Northgate.Domain.Quotes.Review;
using Northgate.Infrastructure.Persistence.Sqlite;
using Northgate.Infrastructure.Quotes.Persistence;
namespace Northgate.Infrastructure.Quotes.Review;
internal sealed class SqliteReviewDecisionRepository(SqliteConnection connection, SqliteTransaction transaction) : IReviewDecisionRepository
{
    public void Append(Guid quoteId, ReviewDecision decision) => SqliteCommands.Execute(connection, transaction,
        "INSERT INTO ReviewDecisions (quote_id,payload) VALUES ($id,$payload);", ("$id", quoteId.ToString()),
        ("$payload", PersistenceJson.Serialize(new ReviewDecisionDocument(decision.Decision, decision.Reason, decision.Actor, decision.RecordedAt))));
}
