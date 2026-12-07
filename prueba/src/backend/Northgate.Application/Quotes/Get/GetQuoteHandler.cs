using Northgate.Application.Quotes.Persistence;
using Northgate.Application.Shared;
namespace Northgate.Application.Quotes.Get;
public sealed class GetQuoteHandler(IQuoteReader reader, TimeProvider clock)
{
    public QuoteResult Handle(Guid id)
    {
        var quote = reader.Find(id) ?? throw new ResourceNotFoundException("QUOTE_NOT_FOUND", "This quote was not found.");
        return new QuoteResult(quote.Snapshot, quote.StatusAt(clock.GetUtcNow().UtcDateTime));
    }
}
