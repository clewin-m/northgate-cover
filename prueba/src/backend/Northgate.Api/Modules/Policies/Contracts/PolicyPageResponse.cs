namespace Northgate.Api.Modules.Policies.Contracts;

public sealed record PolicyPageResponse(PolicySummaryResponse[] Items, int TotalCount, int Page, int PageSize);
