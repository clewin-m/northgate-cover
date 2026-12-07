using Northgate.Domain.Quotes.Review;
namespace Northgate.Application.Quotes.Review;
public interface IReviewDecisionRepository { void Append(Guid quoteId, ReviewDecision decision); }
