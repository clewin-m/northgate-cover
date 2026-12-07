using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;

namespace Northgate.Api.Modules.Quotes.Contracts;

public sealed record QuoteResponse(Guid Id, string BusinessName, BusinessType BusinessType, string InsuredValue,
    DateOnly StartDate, DateOnly EndDate, DateOnly EndDateExclusive, string AnnualPremium, string Currency,
    DateTime CreatedAt, DateTime ExpiresAt, string RatingRuleId, QuoteStatus Status, QuoteReviewResponse Review, Guid? PolicyId = null);
