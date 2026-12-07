using Northgate.Domain.Policies.History;

namespace Northgate.Api.Modules.Policies.Contracts;

public sealed record PolicyVersionResponse(Guid Id, int Sequence, ChangeType Type, DateOnly EffectiveDate, string InsuredValue,
    string AnnualPremium, DateTime RecordedAt, string Actor, string Reason);
