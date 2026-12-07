using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;
using Xunit;
namespace Northgate.Api.Tests.Domain;
public sealed class PolicyEndorsementTests
{
    [Theory]
    [InlineData(0,"POLICY_NOT_ACTIVE")]
    [InlineData(10,"POLICY_CHANGE_CLOSED")]
    public void Cancellation_state_guards_apply_without_http(int days, string code)
    {
        var now = new DateTime(2026,12,7,15,0,0,DateTimeKind.Utc);
        var quote=Quote.Create("Synthetic Domain",BusinessType.Office,InsuredValue.FromAmount(100000m),DateOnly.FromDateTime(now),now,new ReviewPolicy("high-value-v1",Money.Exact(500000m)));
        var policy=Policy.Issue(quote,"NC-00000001",now,"agent-demo");
        var closed=Policy.Restore(policy.Snapshot with { ScheduledCancellationDate=DateOnly.FromDateTime(now).AddDays(days) });
        Assert.Equal(code,Assert.Throws<DomainRuleException>(()=>closed.Endorse(InsuredValue.FromAmount(200000m),DateOnly.FromDateTime(now),"Synthetic reason.",1,now,"agent-demo")).Code);
    }
    [Fact]
    public void Future_start_policy_rejects_an_effective_date_before_cover_begins()
    {
        var now = new DateTime(2026,12,7,15,0,0,DateTimeKind.Utc);
        var quote=Quote.Create("Synthetic Future Domain",BusinessType.Office,InsuredValue.FromAmount(100000m),new DateOnly(2026,12,10),now,new ReviewPolicy("high-value-v1",Money.Exact(500000m)));
        var policy=Policy.Issue(quote,"NC-00000001",now,"agent-demo");
        Assert.Equal("VALIDATION_FAILED",Assert.Throws<DomainRuleException>(()=>policy.Endorse(InsuredValue.FromAmount(200000m),new DateOnly(2026,12,7),"Synthetic reason.",1,now,"agent-demo")).Code);
    }
}
