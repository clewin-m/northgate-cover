using Northgate.Domain.Quotes;
namespace Northgate.Application.Quotes.Persistence;
public interface IQuoteReader { Quote? Find(Guid id); }
