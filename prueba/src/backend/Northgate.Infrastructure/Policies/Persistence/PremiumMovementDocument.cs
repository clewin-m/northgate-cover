using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Policies.Persistence;

internal sealed record PremiumMovementDocument(Guid Id, int VersionSequence, ChangeType Type, string Amount, DateOnly EffectiveDate,
    DateTime RecordedAt, string Actor, string Reason);
