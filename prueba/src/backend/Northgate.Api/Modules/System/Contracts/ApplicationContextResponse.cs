
namespace Northgate.Api.Modules.System.Contracts;

public sealed record ApplicationContextResponse(DateTime ServerTime, DateOnly BusinessDate, string BusinessTimeZone,
    DateOnly MinimumStartDate, DateOnly MaximumStartDate, string Currency, ReviewRuleResponse ReviewRule);
