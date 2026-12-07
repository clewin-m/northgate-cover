using System.Globalization;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Rating;

public sealed record InsuredValue
{
    public decimal Amount { get; }
    private InsuredValue(decimal amount) => Amount = amount;

    public static InsuredValue FromAmount(decimal amount)
    {
        if (amount < 10000m || amount > 2000000m || decimal.Round(amount, 2) != amount)
            throw DomainRuleException.Invalid("insuredValue", "Enter an insured value between EUR 10,000.00 and EUR 2,000,000.00 with two decimals.");
        return new InsuredValue(amount);
    }

    public override string ToString() => Amount.ToString("0.00", CultureInfo.InvariantCulture);
}
