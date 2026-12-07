using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;
using Xunit;

namespace Northgate.Api.Tests.Domain;

public sealed class QuoteAggregateTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 15, 0, 0, DateTimeKind.Utc);
    private static Quote Create(decimal value = 500000.01m) => Quote.Create("Synthetic Domain Office", BusinessType.Office,
        InsuredValue.FromAmount(value), DateOnly.FromDateTime(Now), Now, new ReviewPolicy("high-value-v1", Money.Exact(500000m)));

    [Fact]
    public void Domain_rejects_invalid_insured_values_without_http_validation()
    {
        foreach (var value in new[] { 9999.99m, 2000000.01m, 10000.001m })
            Assert.Equal("VALIDATION_FAILED", Assert.Throws<DomainRuleException>(() => InsuredValue.FromAmount(value)).Code);
    }

    [Fact]
    public void Aggregate_requires_review_even_when_application_and_http_are_bypassed()
    {
        var quote = Create();
        Assert.Equal("QUOTE_REVIEW_REQUIRED", Assert.Throws<DomainRuleException>(() => Policy.Issue(quote, "NC-00000001", Now, "agent-demo")).Code);
        quote.Review(ReviewOutcome.Approved, "Synthetic domain approval.", "agent-demo", Now);
        var policy = Policy.Issue(quote, "NC-00000001", Now, "agent-demo");
        quote.MarkIssued(policy.Snapshot.Id, Now);
        Assert.Equal("QUOTE_ALREADY_ISSUED", Assert.Throws<DomainRuleException>(() => quote.EnsureIssuable(Now)).Code);
    }

    [Fact]
    public void Issue_preserves_quoted_premium_and_creates_immutable_audited_history()
    {
        var quote = Create(100000m);
        var policy = Policy.Issue(quote, "NC-00000001", Now, "agent-demo");
        Assert.Equal(150m, policy.Snapshot.AnnualPremium.Amount);
        var movement = Assert.Single(policy.Snapshot.Movements);
        Assert.Equal(quote.Snapshot.AnnualPremium, movement.Amount);
        Assert.Equal("agent-demo", movement.Actor);
        Assert.Equal(Now, movement.RecordedAt);
        var changedCopy = policy.Snapshot.Movements.Add(movement);
        Assert.Equal(2, changedCopy.Length);
        Assert.Single(policy.Snapshot.Movements);
    }

    [Fact]
    public void Coverage_term_rejects_an_invalid_interval()
    {
        var start = new DateOnly(2026, 12, 7);
        Assert.Throws<ArgumentOutOfRangeException>(() => CoverageTerm.FromDates(start, start));
    }

    [Fact]
    public void Expiry_is_enforced_at_the_exact_instant_in_the_aggregate()
    {
        var quote = Create();
        var expiresAt = quote.Snapshot.ExpiresAt;
        Assert.Equal("QUOTE_EXPIRED", Assert.Throws<DomainRuleException>(() => quote.Review(ReviewOutcome.Approved, "Synthetic review.", "agent-demo", expiresAt)).Code);
        Assert.Equal("QUOTE_EXPIRED", Assert.Throws<DomainRuleException>(() => quote.EnsureIssuable(expiresAt)).Code);
    }
}
