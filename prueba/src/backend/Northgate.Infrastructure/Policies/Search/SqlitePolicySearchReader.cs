using System.Globalization;
using Northgate.Application.Policies.Search;
using Northgate.Infrastructure.Persistence.Sqlite;
using Northgate.Infrastructure.Policies.Persistence;

namespace Northgate.Infrastructure.Policies.Search;

internal sealed class SqlitePolicySearchReader(SqliteConnectionFactory connections) : IPolicySearchReader
{
    // Status filtering mirrors Policy.StatusAt; frozen-clock search/detail tests enforce parity.
    private const string Filter = """
        FROM Policies
        WHERE ($search='' OR contains_insensitive(json_extract(payload,'$.businessName'),$search)
            OR contains_insensitive(json_extract(payload,'$.policyNumber'),$search))
        AND ($status='' OR CASE
            WHEN json_extract(payload,'$.scheduledCancellationDate') <= $today THEN 'cancelled'
            WHEN json_extract(payload,'$.endDateExclusive') <= $today THEN 'expired'
            ELSE 'active' END = $status)
        """;

    public PolicySearchPage Search(PolicySearchQuery query, DateOnly businessDate)
    {
        using var connection = connections.Open();
        connection.CreateFunction<string, string, bool>("contains_insensitive",
            (value, search) => value.Contains(search, StringComparison.OrdinalIgnoreCase), isDeterministic: true);
        using var transaction = SqliteOperation.Run(() => connection.BeginTransaction(deferred: true));
        (string Name, object Value)[] parameters =
        [
            ("$search", query.Search ?? ""),
            ("$status", query.Status?.ToString().ToLowerInvariant() ?? ""),
            ("$today", businessDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
        ];
        var count = Convert.ToInt32(SqliteCommands.Scalar(connection, transaction, "SELECT COUNT(*) " + Filter + ";", parameters));
        var ids = SqliteCommands.Payloads(connection, transaction,
            "SELECT id " + Filter + " ORDER BY json_extract(payload,'$.policyNumber') COLLATE BINARY, id LIMIT $limit OFFSET $offset;",
            [.. parameters, ("$limit", query.PageSize), ("$offset", ((long)query.Page - 1) * query.PageSize)]);
        var policies = ids.Select(id => SqlitePolicyRepository.Find(connection, transaction, Guid.Parse(id))!).ToArray();
        return new PolicySearchPage(policies, count);
    }
}
