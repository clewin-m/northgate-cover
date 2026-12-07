using Northgate.Domain.Policies;
namespace Northgate.Application.Policies;
public sealed record PolicyResult(PolicySnapshot Snapshot, PolicyStatus Status, bool CoverageHasStarted);
