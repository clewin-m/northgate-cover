using Northgate.Domain.Shared;
namespace Northgate.Domain.Quotes.Review;
public sealed record QuoteReview(string RuleId, Money Threshold, bool Required, string Explanation,
    ReviewState State, ReviewDecision? Decision = null);
