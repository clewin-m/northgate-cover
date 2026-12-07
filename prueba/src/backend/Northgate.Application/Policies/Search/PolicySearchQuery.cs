using Northgate.Domain.Policies;

namespace Northgate.Application.Policies.Search;

public sealed record PolicySearchQuery(string? Search = null, PolicyStatus? Status = null, int Page = 1, int PageSize = 20);
