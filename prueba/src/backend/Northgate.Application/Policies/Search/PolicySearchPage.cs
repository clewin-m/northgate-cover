using Northgate.Domain.Policies;

namespace Northgate.Application.Policies.Search;

public sealed record PolicySearchPage(IReadOnlyList<Policy> Items, int TotalCount);
