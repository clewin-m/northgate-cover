using Microsoft.Extensions.DependencyInjection;
using Northgate.Application.Persistence;
using Northgate.Application.Policies.Persistence;
using Northgate.Application.Quotes.Persistence;
using Northgate.Application.Shared;
using Northgate.Infrastructure.Persistence.Sqlite;
using Northgate.Infrastructure.Policies.Persistence;
using Northgate.Infrastructure.Policies.Search;
using Northgate.Application.Policies.Search;
using Northgate.Infrastructure.Quotes.Persistence;

namespace Northgate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSqliteInfrastructure(this IServiceCollection services, Func<IServiceProvider, string> databasePath)
    {
        services.AddSingleton(provider => new SqliteDatabaseOptions(databasePath(provider)));
        services.AddSingleton<SqliteConnectionFactory>();
        services.AddSingleton<SqliteMigrationRunner>();
        services.AddSingleton<IUnitOfWorkFactory, SqliteUnitOfWorkFactory>();
        services.AddSingleton<IQuoteReader, SqliteQuoteReader>();
        services.AddSingleton<IPolicyReader, SqlitePolicyReader>();
        services.AddSingleton<IPolicySearchReader, SqlitePolicySearchReader>();
        services.AddSingleton<IPersistenceHealthCheck, SqliteHealthCheck>();
        return services;
    }

    public static void InitializePersistence(this IServiceProvider services) => services.GetRequiredService<SqliteMigrationRunner>().Run();
}
