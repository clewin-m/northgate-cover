using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;

namespace Northgate.Api.Modules.Policies.Contracts;

public sealed record PolicyResponse(Guid Id, string PolicyNumber, Guid QuoteId, string BusinessName, BusinessType BusinessType,
    DateOnly StartDate, DateOnly EndDate, DateOnly EndDateExclusive, string Currency, PolicyStatus Status,
    bool CoverageHasStarted, string InsuredValue, string AnnualPremiumInForce, int Version, DateTime IssuedAt,
    PolicyVersionResponse[] Versions, PremiumMovementResponse[] Movements, DateOnly? ScheduledCancellationDate = null);
