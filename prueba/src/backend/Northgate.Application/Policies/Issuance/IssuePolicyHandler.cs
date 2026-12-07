using Northgate.Application.Persistence;
using Northgate.Application.Shared;
using Northgate.Domain.Policies;
namespace Northgate.Application.Policies.Issuance;
public sealed class IssuePolicyHandler(IUnitOfWorkFactory units, TimeProvider clock, ICurrentAgent agent)
{
    public PolicyResult Handle(Guid quoteId)
    {
        using var unit = units.Begin();
        var quote = unit.Quotes.GetForUpdate(quoteId)
            ?? throw new ResourceNotFoundException("QUOTE_NOT_FOUND", "This quote was not found.");
        var now = clock.GetUtcNow().UtcDateTime;
        quote.EnsureIssuable(now);
        var policy = Policy.Issue(quote, unit.PolicyNumbers.Next(), now, agent.Id);
        quote.MarkIssued(policy.Snapshot.Id, now);
        unit.Policies.Add(policy);
        unit.Quotes.Update(quote);
        unit.Commit();
        return new PolicyResult(policy.Snapshot, policy.StatusAt(now), policy.CoverageHasStartedAt(now), policy.VersionInForceAt(now));
    }
}
