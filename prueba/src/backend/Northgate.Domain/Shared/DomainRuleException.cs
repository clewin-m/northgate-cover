namespace Northgate.Domain.Shared;

public sealed class DomainRuleException(string code, string message,
    IReadOnlyDictionary<string, string[]>? fieldErrors = null, Guid? existingPolicyId = null) : Exception(message)
{
    public string Code { get; } = code;
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; } = fieldErrors ?? new Dictionary<string, string[]>();
    public Guid? ExistingPolicyId { get; } = existingPolicyId;

    public static DomainRuleException Invalid(string field, string message) => new(
        "VALIDATION_FAILED", "Correct the highlighted fields and try again.",
        new Dictionary<string, string[]> { [field] = [message] });
}
