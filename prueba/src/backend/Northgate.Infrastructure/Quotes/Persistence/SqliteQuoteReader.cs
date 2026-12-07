using Northgate.Application.Quotes.Persistence;
using Northgate.Domain.Quotes;
using Northgate.Infrastructure.Persistence.Sqlite;
namespace Northgate.Infrastructure.Quotes.Persistence;
internal sealed class SqliteQuoteReader(SqliteConnectionFactory connections) : IQuoteReader
{
    public Quote? Find(Guid id)
    {
        using var connection = connections.Open();
        return SqliteQuoteRepository.Find(connection, null, id);
    }
}
