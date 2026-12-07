using Northgate.Domain.Policies.History;
using Northgate.Domain.Quotes;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Policies;

public sealed class Policy
{
    public PolicySnapshot Snapshot { get; }
    private Policy(PolicySnapshot snapshot) => Snapshot = snapshot;

    public static Policy Issue(Quote quote, string policyNumber, DateTime utcNow, string actor)
    {
        quote.EnsureIssuable(utcNow);
        var source = quote.Snapshot;
        var normalizedActor = RequiredText.Normalize(actor, 100, "actor");
        var reason = $"Policy issued from quote {source.Id}.";
        var version = new PolicyVersion(Guid.NewGuid(), 1, ChangeType.Issue, source.Term.StartDate,
            source.InsuredValue, source.AnnualPremium, utcNow, normalizedActor, reason);
        var movement = new PremiumMovement(Guid.NewGuid(), 1, ChangeType.Issue, source.AnnualPremium,
            source.Term.StartDate, utcNow, normalizedActor, reason);
        return new Policy(new PolicySnapshot(Guid.NewGuid(), RequiredText.Normalize(policyNumber, 32, "policyNumber"),
            source.Id, source.BusinessName, source.BusinessType, source.Term, source.InsuredValue,
            source.AnnualPremium, utcNow, [version], [movement]));
    }

    public static Policy Restore(PolicySnapshot snapshot) => new(snapshot);
    public bool CoverageHasStartedAt(DateTime utcNow) => DateOnly.FromDateTime(utcNow) >= Snapshot.Term.StartDate;
    public PolicyStatus StatusAt(DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        if (Snapshot.ScheduledCancellationDate is { } cancellation && today >= cancellation) return PolicyStatus.Cancelled;
        return today >= Snapshot.Term.EndDateExclusive ? PolicyStatus.Expired : PolicyStatus.Active;
    }
}
