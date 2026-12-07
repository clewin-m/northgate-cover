using Northgate.Domain.Policies;
using Northgate.Domain.Policies.History;
namespace Northgate.Application.Policies;
public sealed record PolicyResult(PolicySnapshot Snapshot, PolicyStatus Status, bool CoverageHasStarted, PolicyVersion VersionInForce);
