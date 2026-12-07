using Northgate.Domain.Shared;
namespace Northgate.Domain.Policies.History;
public sealed record PremiumMovement(Guid Id, int VersionSequence, ChangeType Type, Money Amount,
    DateOnly EffectiveDate, DateTime RecordedAt, string Actor, string Reason);
