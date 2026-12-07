using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Quotes.Persistence;

internal sealed record QuoteDocument(Guid Id, string BusinessName, BusinessType BusinessType, string InsuredValue,
    DateOnly StartDate, DateOnly EndDate, DateOnly EndDateExclusive, string AnnualPremium, string Currency,
    DateTime CreatedAt, DateTime ExpiresAt, string RatingRuleId, QuoteStatus Status, QuoteReviewDocument Review, Guid? PolicyId = null);
