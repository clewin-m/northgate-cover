using Northgate.Application.Persistence;
using Northgate.Application.Shared;

namespace Northgate.Application.Policies.Cancellation;

public sealed class CancelPolicyHandler(IUnitOfWorkFactory units, TimeProvider clock, ICurrentAgent agent)
{
    public PolicyResult Handle(CancelPolicyCommand command)
    {
        using var unit = units.Begin();
        var policy = unit.Policies.GetForUpdate(command.PolicyId)
            ?? throw new ResourceNotFoundException("POLICY_NOT_FOUND", "This policy was not found.");
        var now = clock.GetUtcNow().UtcDateTime;
        policy.Cancel(command.EffectiveDate, command.Reason, command.ExpectedVersion, now, agent.Id);
        unit.Policies.UpdateWithHistory(policy, command.ExpectedVersion);
        unit.Commit();
        return new PolicyResult(policy.Snapshot, policy.StatusAt(now), policy.CoverageHasStartedAt(now), policy.VersionInForceAt(now));
    }
}
