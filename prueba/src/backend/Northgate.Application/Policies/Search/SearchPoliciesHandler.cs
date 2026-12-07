using Northgate.Domain.Shared;

namespace Northgate.Application.Policies.Search;

public sealed class SearchPoliciesHandler(IPolicySearchReader reader, TimeProvider clock)
{
    public PolicyPageResult Handle(PolicySearchQuery query)
    {
        if (query.Search?.Length > 200)
            throw DomainRuleException.Invalid("search", "Use at most 200 characters for policy search.");
        if (query.Page < 1)
            throw DomainRuleException.Invalid("page", "Choose page 1 or later.");
        if (query.PageSize is < 1 or > 100)
            throw DomainRuleException.Invalid("pageSize", "Choose between 1 and 100 policies per page.");
        if (query.Status is { } status && !Enum.IsDefined(status))
            throw DomainRuleException.Invalid("status", "Choose active, cancelled, or expired.");
        var now = clock.GetUtcNow().UtcDateTime;
        var result = reader.Search(query with { Search = query.Search?.Trim() }, DateOnly.FromDateTime(now));
        return new PolicyPageResult(result.Items.Select(policy => new PolicyResult(policy.Snapshot,
            policy.StatusAt(now), policy.CoverageHasStartedAt(now), policy.VersionInForceAt(now))).ToArray(),
            result.TotalCount, query.Page, query.PageSize);
    }
}

