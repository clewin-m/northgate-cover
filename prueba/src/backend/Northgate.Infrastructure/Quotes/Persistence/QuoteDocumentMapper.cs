using System.Globalization;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Infrastructure.Quotes.Persistence;

internal static class QuoteDocumentMapper
{
    public static QuoteDocument FromDomain(Quote quote)
    {
        var state = quote.Snapshot;
        var review = state.Review;
        var decision = review.Decision is { } value
            ? new ReviewDecisionDocument(value.Decision, value.Reason, value.Actor, value.RecordedAt) : null;
        return new QuoteDocument(state.Id, state.BusinessName, state.BusinessType, state.InsuredValue.ToString(),
            state.Term.StartDate, state.Term.EndDate, state.Term.EndDateExclusive, state.AnnualPremium.ToString(),
            "EUR", state.CreatedAt, state.ExpiresAt, state.RatingRuleId, state.Status,
            new QuoteReviewDocument(review.RuleId, review.Threshold.ToString(), review.Required,
                review.Explanation, review.State, decision), state.PolicyId);
    }

    public static Quote ToDomain(QuoteDocument document)
    {
        var review = document.Review;
        var decision = review.Decision is { } value
            ? new ReviewDecision(value.Decision, value.Reason, value.Actor, value.RecordedAt) : null;
        return Quote.Restore(new QuoteSnapshot(document.Id, document.BusinessName, document.BusinessType,
            InsuredValue.FromAmount(decimal.Parse(document.InsuredValue, CultureInfo.InvariantCulture)),
            CoverageTerm.FromDates(document.StartDate, document.EndDateExclusive),
            Money.Exact(decimal.Parse(document.AnnualPremium, CultureInfo.InvariantCulture)),
            document.CreatedAt, document.ExpiresAt, document.RatingRuleId, document.Status,
            new QuoteReview(review.RuleId, Money.Exact(decimal.Parse(review.Threshold, CultureInfo.InvariantCulture)),
                review.Required, review.Explanation, review.State, decision), document.PolicyId));
    }
}
