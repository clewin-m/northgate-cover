using Northgate.Domain.Rating;
using Northgate.Domain.Shared;
namespace Northgate.Domain.Policies.History;
public sealed record PolicyVersion(Guid Id, int Sequence, ChangeType Type, DateOnly EffectiveDate,
    InsuredValue InsuredValue, Money AnnualPremium, DateTime RecordedAt, string Actor, string Reason);
