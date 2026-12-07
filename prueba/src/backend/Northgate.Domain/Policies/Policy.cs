using Northgate.Domain.Policies.History;
using Northgate.Domain.Quotes;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Policies;

public sealed class Policy
{
    public PolicySnapshot Snapshot { get; private set; }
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
    public PolicyVersion VersionInForceAt(DateTime utcNow) => VersionInForceOn(DateOnly.FromDateTime(utcNow));

    private PolicyVersion VersionInForceOn(DateOnly date) => Snapshot.Versions
        .Where(version => version.EffectiveDate <= date)
        .OrderBy(version => version.EffectiveDate).ThenBy(version => version.Sequence).LastOrDefault()
        ?? Snapshot.Versions[0];

    public void Endorse(InsuredValue value, DateOnly effectiveDate, string reason, int expectedVersion, DateTime utcNow, string actor)
    {
        var previous = EnsureChangeAllowed(effectiveDate, expectedVersion, utcNow);
        var normalizedReason = RequiredText.Normalize(reason, 500, "reason");
        var normalizedActor = RequiredText.Normalize(actor, 100, "actor");
        var premium = PremiumCalculator.Annual(value, Snapshot.BusinessType);
        var amount = Prorate(premium.Amount - previous.AnnualPremium.Amount, effectiveDate);
        var sequence = previous.Sequence + 1;
        var version = new PolicyVersion(Guid.NewGuid(), sequence, ChangeType.Endorsement, effectiveDate,
            value, premium, utcNow, normalizedActor, normalizedReason);
        var movement = new PremiumMovement(Guid.NewGuid(), sequence, ChangeType.Endorsement, amount,
            effectiveDate, utcNow, normalizedActor, normalizedReason);
        Snapshot = Snapshot with { Versions = Snapshot.Versions.Add(version), Movements = Snapshot.Movements.Add(movement) };
    }

    public void Cancel(DateOnly effectiveDate, string reason, int expectedVersion, DateTime utcNow, string actor)
    {
        var previous = EnsureChangeAllowed(effectiveDate, expectedVersion, utcNow);
        var normalizedReason = RequiredText.Normalize(reason, 500, "reason");
        var normalizedActor = RequiredText.Normalize(actor, 100, "actor");
        var inForce = VersionInForceOn(effectiveDate);
        var refund = Prorate(-inForce.AnnualPremium.Amount, effectiveDate);
        var sequence = previous.Sequence + 1;
        var version = new PolicyVersion(Guid.NewGuid(), sequence, ChangeType.Cancellation, effectiveDate,
            inForce.InsuredValue, Money.Exact(0m), utcNow, normalizedActor, normalizedReason);
        var movement = new PremiumMovement(Guid.NewGuid(), sequence, ChangeType.Cancellation, refund,
            effectiveDate, utcNow, normalizedActor, normalizedReason);
        Snapshot = Snapshot with
        {
            ScheduledCancellationDate = effectiveDate,
            Versions = Snapshot.Versions.Add(version),
            Movements = Snapshot.Movements.Add(movement)
        };
    }

    private PolicyVersion EnsureChangeAllowed(DateOnly effectiveDate, int expectedVersion, DateTime utcNow)
    {
        if (StatusAt(utcNow) != PolicyStatus.Active)
            throw new DomainRuleException("POLICY_NOT_ACTIVE", "Only an active policy can be changed.");
        if (Snapshot.ScheduledCancellationDate is not null)
            throw new DomainRuleException("POLICY_CHANGE_CLOSED", "A recorded cancellation closes further policy changes.");
        var previous = Snapshot.Versions[^1];
        if (expectedVersion != previous.Sequence)
            throw new DomainRuleException("VERSION_CONFLICT", "This policy has changed. Reload it before submitting another change.");
        var today = DateOnly.FromDateTime(utcNow);
        if (effectiveDate < today || effectiveDate < Snapshot.Term.StartDate || effectiveDate >= Snapshot.Term.EndDateExclusive)
            throw DomainRuleException.Invalid("effectiveDate", "Choose today or later, within the policy's cover period (UTC business date).");
        if (effectiveDate < previous.EffectiveDate)
            throw new DomainRuleException("CHANGE_ORDER_CONFLICT", "Choose an effective date on or after the latest recorded change.");
        return previous;
    }

    private Money Prorate(decimal annualAmount, DateOnly effectiveDate)
    {
        var remainingDays = Snapshot.Term.EndDateExclusive.DayNumber - effectiveDate.DayNumber;
        var termDays = Snapshot.Term.EndDateExclusive.DayNumber - Snapshot.Term.StartDate.DayNumber;
        return Money.Rounded(annualAmount * remainingDays / termDays);
    }
    public bool CoverageHasStartedAt(DateTime utcNow) => DateOnly.FromDateTime(utcNow) >= Snapshot.Term.StartDate;
    public PolicyStatus StatusAt(DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        if (Snapshot.ScheduledCancellationDate is { } cancellation && today >= cancellation) return PolicyStatus.Cancelled;
        return today >= Snapshot.Term.EndDateExclusive ? PolicyStatus.Expired : PolicyStatus.Active;
    }
}
