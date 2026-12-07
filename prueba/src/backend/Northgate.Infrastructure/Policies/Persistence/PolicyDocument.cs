using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Policies.Persistence;

internal sealed record PolicyDocument(Guid Id, string PolicyNumber, Guid QuoteId, string BusinessName, BusinessType BusinessType,
    DateOnly StartDate, DateOnly EndDate, DateOnly EndDateExclusive, string Currency, PolicyStatus Status,
    bool CoverageHasStarted, string InsuredValue, string AnnualPremiumInForce, int Version, DateTime IssuedAt,
    PolicyVersionDocument[] Versions, PremiumMovementDocument[] Movements, DateOnly? ScheduledCancellationDate = null);
