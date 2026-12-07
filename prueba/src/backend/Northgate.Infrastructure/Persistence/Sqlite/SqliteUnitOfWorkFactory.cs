using Northgate.Application.Persistence;
namespace Northgate.Infrastructure.Persistence.Sqlite;
internal sealed class SqliteUnitOfWorkFactory(SqliteConnectionFactory connections) : IUnitOfWorkFactory
{
    public IInsuranceUnitOfWork Begin() => new SqliteUnitOfWork(connections);
}
