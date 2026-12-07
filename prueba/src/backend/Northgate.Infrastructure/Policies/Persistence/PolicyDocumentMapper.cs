using System.Collections.Immutable;
using System.Globalization;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Infrastructure.Policies.Persistence;

internal static class PolicyDocumentMapper
{
    public static PolicyDocument FromDomain(Policy policy)
    {
        var state = policy.Snapshot;
        return new PolicyDocument(state.Id, state.PolicyNumber, state.QuoteId, state.BusinessName, state.BusinessType,
            state.Term.StartDate, state.Term.EndDate, state.Term.EndDateExclusive, "EUR", PolicyStatus.Active,
            policy.CoverageHasStartedAt(state.IssuedAt), state.InsuredValue.ToString(), state.AnnualPremium.ToString(),
            state.Versions.Length, state.IssuedAt, state.Versions.Select(FromVersion).ToArray(),
            state.Movements.Select(FromMovement).ToArray(), state.ScheduledCancellationDate);
    }

    public static PolicyVersionDocument FromVersion(PolicyVersion value) => new(value.Id, value.Sequence,
        value.Type, value.EffectiveDate, value.InsuredValue.ToString(), value.AnnualPremium.ToString(),
        value.RecordedAt, value.Actor, value.Reason);

    public static PremiumMovementDocument FromMovement(PremiumMovement value) => new(value.Id, value.VersionSequence,
        value.Type, value.Amount.ToString(), value.EffectiveDate, value.RecordedAt, value.Actor, value.Reason);

    public static Policy ToDomain(PolicyDocument value) => Policy.Restore(new PolicySnapshot(value.Id, value.PolicyNumber,
        value.QuoteId, value.BusinessName, value.BusinessType, CoverageTerm.FromDates(value.StartDate, value.EndDateExclusive),
        InsuredValue.FromAmount(Parse(value.InsuredValue)), Money.Exact(Parse(value.AnnualPremiumInForce)), value.IssuedAt,
        value.Versions.Select(version => new PolicyVersion(version.Id, version.Sequence, version.Type,
            version.EffectiveDate, InsuredValue.FromAmount(Parse(version.InsuredValue)), Money.Exact(Parse(version.AnnualPremium)),
            version.RecordedAt, version.Actor, version.Reason)).ToImmutableArray(),
        value.Movements.Select(movement => new PremiumMovement(movement.Id, movement.VersionSequence, movement.Type,
            Money.Exact(Parse(movement.Amount)), movement.EffectiveDate, movement.RecordedAt, movement.Actor, movement.Reason)).ToImmutableArray(),
        value.ScheduledCancellationDate));

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
