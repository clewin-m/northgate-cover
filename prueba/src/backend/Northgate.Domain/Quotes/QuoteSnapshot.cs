using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Quotes;

public sealed record QuoteSnapshot(Guid Id, string BusinessName, BusinessType BusinessType,
    InsuredValue InsuredValue, CoverageTerm Term, Money AnnualPremium, DateTime CreatedAt,
    DateTime ExpiresAt, string RatingRuleId, QuoteStatus Status, QuoteReview Review, Guid? PolicyId = null);
