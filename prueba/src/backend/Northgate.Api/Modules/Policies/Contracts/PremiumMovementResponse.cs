using Northgate.Domain.Policies.History;

namespace Northgate.Api.Modules.Policies.Contracts;

public sealed record PremiumMovementResponse(Guid Id, int VersionSequence, ChangeType Type, string Amount, DateOnly EffectiveDate,
    DateTime RecordedAt, string Actor, string Reason);
