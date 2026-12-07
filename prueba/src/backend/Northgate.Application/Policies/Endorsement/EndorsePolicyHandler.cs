using Northgate.Application.Persistence;
using Northgate.Application.Shared;
using Northgate.Domain.Rating;

namespace Northgate.Application.Policies.Endorsement;

public sealed class EndorsePolicyHandler(IUnitOfWorkFactory units, TimeProvider clock, ICurrentAgent agent)
{
    public PolicyResult Handle(EndorsePolicyCommand command)
    {
        using var unit = units.Begin();
        var policy = unit.Policies.GetForUpdate(command.PolicyId)
            ?? throw new ResourceNotFoundException("POLICY_NOT_FOUND", "This policy was not found.");
        var now = clock.GetUtcNow().UtcDateTime;
        policy.Endorse(InsuredValue.FromAmount(command.InsuredValue), command.EffectiveDate, command.Reason,
            command.ExpectedVersion, now, agent.Id);
        unit.Policies.UpdateWithHistory(policy, command.ExpectedVersion);
        unit.Commit();
        return new PolicyResult(policy.Snapshot, policy.StatusAt(now), policy.CoverageHasStartedAt(now), policy.VersionInForceAt(now));
    }
}
