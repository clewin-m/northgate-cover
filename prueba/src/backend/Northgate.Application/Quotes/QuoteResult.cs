using Northgate.Domain.Quotes;
namespace Northgate.Application.Quotes;
public sealed record QuoteResult(QuoteSnapshot Snapshot, QuoteStatus Status);
