using Northgate.Application.Policies.Persistence;
using Northgate.Application.Shared;
namespace Northgate.Application.Policies.Get;
public sealed class GetPolicyHandler(IPolicyReader reader, TimeProvider clock)
{
    public PolicyResult Handle(Guid id)
    {
        var policy = reader.Find(id) ?? throw new ResourceNotFoundException("POLICY_NOT_FOUND", "This policy was not found.");
        var now = clock.GetUtcNow().UtcDateTime;
        return new PolicyResult(policy.Snapshot, policy.StatusAt(now), policy.CoverageHasStartedAt(now), policy.VersionInForceAt(now));
    }
}
