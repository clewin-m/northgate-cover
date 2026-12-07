using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Policies.Mapping;
using Northgate.Application.Policies.Search;
using Northgate.Domain.Policies;

namespace Northgate.Api.Modules.Policies.Search;

[Route("api/policies")]
public sealed class PolicySearchController(SearchPoliciesHandler searchPolicies) : ApiControllerBase
{
    [HttpGet, EndpointName("searchPolicies")]
    [ProducesResponseType<PolicyPageResponse>(200)]
    public ActionResult<PolicyPageResponse> Search(
        [FromQuery, StringLength(200)] string? search = null,
        [FromQuery, ModelBinder(BinderType = typeof(PolicyStatusQueryBinder))] PolicyStatus? status = null,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        var result = searchPolicies.Handle(new PolicySearchQuery(search, status, page, pageSize));
        return new PolicyPageResponse(result.Items.Select(PolicySummaryResponseMapper.FromResult).ToArray(),
            result.TotalCount, result.Page, result.PageSize);
    }
}
