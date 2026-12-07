namespace Northgate.Application.Policies.Issuance;
public sealed class DuplicatePolicyException(Guid existingPolicyId) : Exception("Open the policy already issued from this quote.")
{
    public Guid ExistingPolicyId { get; } = existingPolicyId;
}
