using Northgate.Application.Persistence;
using Northgate.Application.Shared;
namespace Northgate.Application.Quotes.Review;
public sealed class ReviewQuoteHandler(IUnitOfWorkFactory units, TimeProvider clock, ICurrentAgent agent)
{
    public QuoteResult Handle(ReviewQuoteCommand command)
    {
        using var unit = units.Begin();
        var quote = unit.Quotes.GetForUpdate(command.QuoteId)
            ?? throw new ResourceNotFoundException("QUOTE_NOT_FOUND", "This quote was not found.");
        var now = clock.GetUtcNow().UtcDateTime;
        var decision = quote.Review(command.Decision, command.Reason, agent.Id, now);
        unit.Reviews.Append(command.QuoteId, decision);
        unit.Quotes.Update(quote);
        unit.Commit();
        return new QuoteResult(quote.Snapshot, quote.StatusAt(now));
    }
}
