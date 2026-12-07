using Northgate.Domain.Businesses;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;

namespace Northgate.Infrastructure.Quotes.Persistence;

internal sealed record ReviewDecisionDocument(ReviewOutcome Decision, string Reason, string Actor, DateTime RecordedAt);
