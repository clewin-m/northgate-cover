using Northgate.Api.Modules.Quotes.Contracts;
using Northgate.Application.Quotes;

namespace Northgate.Api.Modules.Quotes.Mapping;

internal static class QuoteResponseMapper
{
    public static QuoteResponse FromResult(QuoteResult result)
    {
        var state = result.Snapshot;
        var review = state.Review;
        var decision = review.Decision is { } value
            ? new ReviewDecisionResponse(value.Decision, value.Reason, value.Actor, value.RecordedAt) : null;
        return new QuoteResponse(state.Id, state.BusinessName, state.BusinessType, state.InsuredValue.ToString(),
            state.Term.StartDate, state.Term.EndDate, state.Term.EndDateExclusive, state.AnnualPremium.ToString(),
            "EUR", state.CreatedAt, state.ExpiresAt, state.RatingRuleId, result.Status,
            new QuoteReviewResponse(review.RuleId, review.Threshold.ToString(), review.Required,
                review.Explanation, review.State, decision), state.PolicyId);
    }
}
