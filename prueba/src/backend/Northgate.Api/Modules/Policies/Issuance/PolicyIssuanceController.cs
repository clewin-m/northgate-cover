using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Policies.Mapping;
using Northgate.Application.Policies.Issuance;

namespace Northgate.Api.Modules.Policies.Issuance;

[Route("api/quotes/{quoteId}/issue")]
public sealed class PolicyIssuanceController(IssuePolicyHandler issue) : ApiControllerBase
{
    [HttpPost, EndpointName("issuePolicy")]
    [ProducesResponseType<PolicyResponse>(201)]
    public ActionResult<PolicyResponse> Issue(Guid quoteId)
    {
        var response = PolicyResponseMapper.FromResult(issue.Handle(quoteId));
        return Created($"/api/policies/{response.Id}", response);
    }
}
