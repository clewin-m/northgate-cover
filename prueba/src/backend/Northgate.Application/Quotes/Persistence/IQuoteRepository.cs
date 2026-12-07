using Northgate.Domain.Quotes;
namespace Northgate.Application.Quotes.Persistence;
public interface IQuoteRepository
{
    // The mutation lock is held until the owning unit of work commits or is disposed.
    Quote? GetForUpdate(Guid id);
    void Add(Quote quote);
    void Update(Quote quote);
}
