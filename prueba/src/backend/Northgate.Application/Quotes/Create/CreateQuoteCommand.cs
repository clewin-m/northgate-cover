using Northgate.Domain.Businesses;
namespace Northgate.Application.Quotes.Create;
public sealed record CreateQuoteCommand(string BusinessName, BusinessType BusinessType, decimal InsuredValue, DateOnly StartDate);
