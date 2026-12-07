using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Application.Policies;

namespace Northgate.Api.Modules.Policies.Mapping;

internal static class PolicySummaryResponseMapper
{
    public static PolicySummaryResponse FromResult(PolicyResult result)
    {
        var state = result.Snapshot;
        return new PolicySummaryResponse(state.Id, state.PolicyNumber, state.QuoteId, state.BusinessName, state.BusinessType,
            state.Term.StartDate, state.Term.EndDate, state.Term.EndDateExclusive, "EUR", result.Status,
            result.CoverageHasStarted, result.VersionInForce.InsuredValue.ToString(), result.VersionInForce.AnnualPremium.ToString(),
            state.Versions.Length, state.IssuedAt, state.ScheduledCancellationDate);
    }
}
