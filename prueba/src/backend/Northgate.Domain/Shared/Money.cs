using System.Globalization;

namespace Northgate.Domain.Shared;

public sealed record Money
{
    public decimal Amount { get; }
    private Money(decimal amount) => Amount = amount;

    public static Money Exact(decimal amount)
    {
        if (decimal.Round(amount, 2, MidpointRounding.AwayFromZero) != amount)
            throw DomainRuleException.Invalid("amount", "Use an amount with at most two decimal places.");
        return new Money(amount);
    }

    public static Money Rounded(decimal amount) => Exact(decimal.Round(amount, 2, MidpointRounding.AwayFromZero));
    public override string ToString() => Amount.ToString("0.00", CultureInfo.InvariantCulture);
}
