using Northgate.Domain.Shared;
namespace Northgate.Application.System;
public sealed record ApplicationContextResult(DateTime ServerTime, DateOnly BusinessDate,
    string ReviewRuleId, Money ReviewThreshold);
