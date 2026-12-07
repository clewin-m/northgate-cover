namespace Northgate.Application.Policies.Search;

public sealed record PolicyPageResult(IReadOnlyList<PolicyResult> Items, int TotalCount, int Page, int PageSize);
