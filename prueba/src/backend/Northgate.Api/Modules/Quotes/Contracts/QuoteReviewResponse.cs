using Northgate.Domain.Quotes.Review;

namespace Northgate.Api.Modules.Quotes.Contracts;

public sealed record QuoteReviewResponse(string RuleId, string Threshold, bool Required, string Explanation, ReviewState State, ReviewDecisionResponse? Decision = null);
