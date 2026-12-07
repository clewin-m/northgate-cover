using Northgate.Domain.Rating;
using Northgate.Domain.Shared;

namespace Northgate.Domain.Quotes.Review;

public sealed class ReviewPolicy(string ruleId, Money threshold)
{
    public string RuleId { get; } = RequiredText.Normalize(ruleId, 100, "ruleId");
    public Money Threshold { get; } = threshold.Amount >= 0 ? threshold : throw new ArgumentOutOfRangeException(nameof(threshold));

    public QuoteReview Evaluate(InsuredValue value)
    {
        var required = value.Amount > Threshold.Amount;
        var explanation = required
            ? FormattableString.Invariant($"Insured value exceeds EUR {Threshold.Amount:N2}; human review is required.")
            : "Human review is not required for this insured value.";
        return new QuoteReview(RuleId, Threshold, required, explanation,
            required ? ReviewState.Pending : ReviewState.NotRequired);
    }
}
