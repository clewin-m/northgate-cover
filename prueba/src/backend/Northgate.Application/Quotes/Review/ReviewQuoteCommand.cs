using Northgate.Domain.Quotes.Review;
namespace Northgate.Application.Quotes.Review;
public sealed record ReviewQuoteCommand(Guid QuoteId, ReviewOutcome Decision, string Reason);
