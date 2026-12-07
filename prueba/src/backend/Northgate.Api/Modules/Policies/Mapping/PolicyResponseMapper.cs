using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Application.Policies;

namespace Northgate.Api.Modules.Policies.Mapping;

internal static class PolicyResponseMapper
{
    public static PolicyResponse FromResult(PolicyResult result)
    {
        var state = result.Snapshot;
        return new PolicyResponse(state.Id, state.PolicyNumber, state.QuoteId, state.BusinessName, state.BusinessType,
            state.Term.StartDate, state.Term.EndDate, state.Term.EndDateExclusive, "EUR", result.Status,
            result.CoverageHasStarted, result.VersionInForce.InsuredValue.ToString(), result.VersionInForce.AnnualPremium.ToString(), state.Versions.Length,
            state.IssuedAt, state.Versions.Select(value => new PolicyVersionResponse(value.Id, value.Sequence, value.Type,
                value.EffectiveDate, value.InsuredValue.ToString(), value.AnnualPremium.ToString(), value.RecordedAt, value.Actor, value.Reason)).ToArray(),
            state.Movements.Select(value => new PremiumMovementResponse(value.Id, value.VersionSequence, value.Type,
                value.Amount.ToString(), value.EffectiveDate, value.RecordedAt, value.Actor, value.Reason)).ToArray(),
            state.ScheduledCancellationDate);
    }
}
