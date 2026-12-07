using Northgate.Domain.Businesses;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Rating;

public static class PremiumCalculator
{
    public const string RuleId = "standard-v1";

    public static Money Annual(InsuredValue value, BusinessType type)
    {
        var rate = type switch
        {
            BusinessType.Office => 1.20m,
            BusinessType.RetailShop => 2.10m,
            BusinessType.Restaurant => 3.40m,
            BusinessType.Workshop => 4.50m,
            _ => throw DomainRuleException.Invalid("businessType", "Choose a supported business type.")
        };
        var premium = value.Amount / 1000m * rate;
        if (value.Amount > 500000m) premium *= 1.10m;
        return Money.Rounded(decimal.Max(150m, premium));
    }
}
