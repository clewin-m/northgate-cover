using Northgate.Application.Persistence;
using Northgate.Application.Policies.Issuance;
using Northgate.Application.Policies.Persistence;
using Northgate.Application.Quotes.Create;
using Northgate.Application.Quotes.Persistence;
using Northgate.Application.Quotes.Review;
using Northgate.Application.Shared;
using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Shared;
using Xunit;

namespace Northgate.Api.Tests.Application;

public sealed class QuoteUseCaseTests
{
    private sealed class Agent : ICurrentAgent { public string Id => "agent-demo"; }

    [Fact]
    public void Application_flow_runs_against_ports_without_http_or_sqlite()
    {
        var persistence = new MemoryUnits();
        var clock = new TestClock();
        var create = new CreateQuoteHandler(persistence, clock, new ReviewPolicy("high-value-v1", Money.Exact(500000m)));
        var quote = create.Handle(new CreateQuoteCommand("Synthetic Port Office", BusinessType.Office, 500000.01m, new DateOnly(2026, 12, 7)));
        var issue = new IssuePolicyHandler(persistence, clock, new Agent());
        Assert.Equal("QUOTE_REVIEW_REQUIRED", Assert.Throws<DomainRuleException>(() => issue.Handle(quote.Snapshot.Id)).Code);
        new ReviewQuoteHandler(persistence, clock, new Agent()).Handle(new ReviewQuoteCommand(quote.Snapshot.Id, ReviewOutcome.Approved, "Synthetic port approval."));
        var policy = issue.Handle(quote.Snapshot.Id);
        Assert.Equal(660m, policy.Snapshot.AnnualPremium.Amount);
        Assert.Single(persistence.Policies);
        Assert.Equal("QUOTE_ALREADY_ISSUED", Assert.Throws<DomainRuleException>(() => issue.Handle(quote.Snapshot.Id)).Code);
    }

    [Fact]
    public void Use_case_does_not_publish_partial_state_when_commit_fails()
    {
        var persistence = new MemoryUnits();
        var clock = new TestClock();
        var quote = new CreateQuoteHandler(persistence, clock, new ReviewPolicy("high-value-v1", Money.Exact(500000m)))
            .Handle(new CreateQuoteCommand("Synthetic Rollback Office", BusinessType.Office, 100000m, new DateOnly(2026, 12, 7)));
        persistence.FailCommit = true;
        Assert.Throws<InvalidOperationException>(() => new IssuePolicyHandler(persistence, clock, new Agent()).Handle(quote.Snapshot.Id));
        Assert.Empty(persistence.Policies);
        Assert.Equal(QuoteStatus.Ready, persistence.Quotes[quote.Snapshot.Id].Status);
        Assert.Equal(0, persistence.Counter);
    }

    // This is a test adapter only. Runtime persistence is exclusively the SQLite infrastructure adapter.
    private sealed class MemoryUnits : IUnitOfWorkFactory
    {
        public Dictionary<Guid, QuoteSnapshot> Quotes { get; set; } = [];
        public Dictionary<Guid, PolicySnapshot> Policies { get; set; } = [];
        public int Counter { get; set; }
        public bool FailCommit { get; set; }
        public IInsuranceUnitOfWork Begin() => new Unit(this);

        private sealed class Unit : IInsuranceUnitOfWork, IQuoteRepository, IPolicyRepository, IReviewDecisionRepository, IPolicyNumberGenerator
        {
            private readonly MemoryUnits owner;
            private readonly Dictionary<Guid, QuoteSnapshot> quotes;
            private readonly Dictionary<Guid, PolicySnapshot> policies;
            private int counter;
            public Unit(MemoryUnits owner) { this.owner = owner; quotes = new(owner.Quotes); policies = new(owner.Policies); counter = owner.Counter; }
            public IQuoteRepository Quotes => this;
            public IPolicyRepository Policies => this;
            public IReviewDecisionRepository Reviews => this;
            public IPolicyNumberGenerator PolicyNumbers => this;
            Quote? IQuoteRepository.GetForUpdate(Guid id) => quotes.TryGetValue(id, out var value) ? Quote.Restore(value) : null;
            void IQuoteRepository.Add(Quote quote) => quotes.Add(quote.Snapshot.Id, quote.Snapshot);
            void IQuoteRepository.Update(Quote quote) => quotes[quote.Snapshot.Id] = quote.Snapshot;
            void IPolicyRepository.Add(Policy policy) => policies.Add(policy.Snapshot.Id, policy.Snapshot);
            Policy? IPolicyRepository.GetForUpdate(Guid id) => policies.TryGetValue(id, out var value) ? Policy.Restore(value) : null;
            void IPolicyRepository.UpdateWithHistory(Policy policy, int previousVersion) => policies[policy.Snapshot.Id] = policy.Snapshot;
            void IReviewDecisionRepository.Append(Guid id, ReviewDecision decision) { }
            string IPolicyNumberGenerator.Next() => $"NC-{++counter:D8}";
            public void Commit()
            {
                if (owner.FailCommit) throw new InvalidOperationException("Synthetic commit failure.");
                owner.Quotes = quotes; owner.Policies = policies; owner.Counter = counter;
            }
            public void Dispose() { }
        }
    }
}
