using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Quotes.Persistence;

internal sealed record QuoteReviewDocument(string RuleId, string Threshold, bool Required, string Explanation, ReviewState State, ReviewDecisionDocument? Decision = null);
