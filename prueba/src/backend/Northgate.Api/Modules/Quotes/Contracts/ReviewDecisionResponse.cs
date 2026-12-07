using Northgate.Domain.Quotes.Review;

namespace Northgate.Api.Modules.Quotes.Contracts;

public sealed record ReviewDecisionResponse(ReviewOutcome Decision, string Reason, string Actor, DateTime RecordedAt);
