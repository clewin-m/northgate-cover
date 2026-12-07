using System.Collections.Immutable;
using Northgate.Domain.Businesses;
using Northgate.Domain.Policies.History;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Policies;

public sealed record PolicySnapshot(Guid Id, string PolicyNumber, Guid QuoteId, string BusinessName,
    BusinessType BusinessType, CoverageTerm Term, InsuredValue InsuredValue, Money AnnualPremium,
    DateTime IssuedAt, ImmutableArray<PolicyVersion> Versions, ImmutableArray<PremiumMovement> Movements,
    DateOnly? ScheduledCancellationDate = null);
