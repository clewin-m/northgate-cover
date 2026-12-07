using Northgate.Domain.Businesses;
using Northgate.Domain.Policies;
using Northgate.Domain.Quotes.Review;
using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Quotes;

public sealed class Quote
{
    public QuoteSnapshot Snapshot { get; private set; }
    private Quote(QuoteSnapshot snapshot) => Snapshot = snapshot;

    public static Quote Create(string businessName, BusinessType businessType, InsuredValue value,
        DateOnly startDate, DateTime utcNow, ReviewPolicy reviewPolicy)
    {
        var name = RequiredText.Normalize(businessName, 200, "businessName");
        var today = DateOnly.FromDateTime(utcNow);
        if (startDate < today || startDate > today.AddDays(60))
            throw DomainRuleException.Invalid("startDate", $"Choose a date from {today:yyyy-MM-dd} through {today.AddDays(60):yyyy-MM-dd} (UTC business date).");
        var premium = PremiumCalculator.Annual(value, businessType);
        var review = reviewPolicy.Evaluate(value);
        return new Quote(new QuoteSnapshot(Guid.NewGuid(), name, businessType, value,
            CoverageTerm.AnnualFrom(startDate), premium, utcNow, utcNow.AddDays(30), PremiumCalculator.RuleId,
            review.Required ? QuoteStatus.PendingReview : QuoteStatus.Ready, review));
    }

    public static Quote Restore(QuoteSnapshot snapshot) => new(snapshot);
    public QuoteStatus StatusAt(DateTime utcNow) => Snapshot.Status != QuoteStatus.Issued && utcNow >= Snapshot.ExpiresAt
        ? QuoteStatus.Expired : Snapshot.Status;

    public ReviewDecision Review(ReviewOutcome outcome, string reason, string actor, DateTime utcNow)
    {
        var normalizedReason = RequiredText.Normalize(reason, 500, "reason");
        if (!Enum.IsDefined(outcome)) throw DomainRuleException.Invalid("decision", "Choose approved or rejected.");
        EnsureUnissuedAndValid(utcNow);
        if (Snapshot.Review.State != ReviewState.Pending)
            throw new DomainRuleException("QUOTE_REVIEW_NOT_PENDING", "Only a quote awaiting review can be reviewed.");
        var decision = new ReviewDecision(outcome, normalizedReason, RequiredText.Normalize(actor, 100, "actor"), utcNow);
        Snapshot = Snapshot with
        {
            Status = outcome == ReviewOutcome.Approved ? QuoteStatus.Approved : QuoteStatus.Rejected,
            Review = Snapshot.Review with
            {
                State = outcome == ReviewOutcome.Approved ? ReviewState.Approved : ReviewState.Rejected,
                Decision = decision
            }
        };
        return decision;
    }

    public void EnsureIssuable(DateTime utcNow)
    {
        EnsureUnissuedAndValid(utcNow);
        if (Snapshot.Review.State == ReviewState.Pending)
            throw new DomainRuleException("QUOTE_REVIEW_REQUIRED", "Approve this quote before issuing a policy.");
        if (Snapshot.Review.State == ReviewState.Rejected)
            throw new DomainRuleException("QUOTE_REJECTED", "This quote was rejected. Create a new quote to continue.");
    }

    public void MarkIssued(Guid policyId, DateTime utcNow)
    {
        EnsureIssuable(utcNow);
        if (policyId == Guid.Empty) throw new ArgumentException("A policy identity is required.", nameof(policyId));
        Snapshot = Snapshot with { Status = QuoteStatus.Issued, PolicyId = policyId };
    }

    private void EnsureUnissuedAndValid(DateTime utcNow)
    {
        if (Snapshot.Status == QuoteStatus.Issued)
            throw new DomainRuleException("QUOTE_ALREADY_ISSUED", "Open the policy already issued from this quote.", existingPolicyId: Snapshot.PolicyId);
        if (utcNow >= Snapshot.ExpiresAt)
            throw new DomainRuleException("QUOTE_EXPIRED", "This quote has expired. Create a new quote to continue.");
    }
}
