namespace Northgate.Domain.Quotes.Review;
public sealed record ReviewDecision(ReviewOutcome Decision, string Reason, string Actor, DateTime RecordedAt);
