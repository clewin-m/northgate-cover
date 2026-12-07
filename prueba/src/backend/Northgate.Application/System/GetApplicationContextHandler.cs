using Northgate.Domain.Quotes.Review;
namespace Northgate.Application.System;
public sealed class GetApplicationContextHandler(TimeProvider clock, ReviewPolicy reviewPolicy)
{
    public ApplicationContextResult Handle()
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return new ApplicationContextResult(now, DateOnly.FromDateTime(now), reviewPolicy.RuleId, reviewPolicy.Threshold);
    }
}
