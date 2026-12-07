using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Policies.Persistence;

internal sealed record PolicyVersionDocument(Guid Id, int Sequence, ChangeType Type, DateOnly EffectiveDate, string InsuredValue,
    string AnnualPremium, DateTime RecordedAt, string Actor, string Reason);
