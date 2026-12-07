using Northgate.Application.Persistence;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;

namespace Northgate.Application.Quotes.Create;

public sealed class CreateQuoteHandler(IUnitOfWorkFactory units, TimeProvider clock, ReviewPolicy reviewPolicy)
{
    public QuoteResult Handle(CreateQuoteCommand command)
    {
        using var unit = units.Begin();
        var now = clock.GetUtcNow().UtcDateTime;
        var quote = Quote.Create(command.BusinessName, command.BusinessType, InsuredValue.FromAmount(command.InsuredValue),
            command.StartDate, now, reviewPolicy);
        unit.Quotes.Add(quote);
        unit.Commit();
        return new QuoteResult(quote.Snapshot, quote.StatusAt(now));
    }
}
