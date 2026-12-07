using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Policies.Mapping;
using Northgate.Application.Policies.Get;

namespace Northgate.Api.Modules.Policies;

[Route("api/policies")]
public sealed class PoliciesController(GetPolicyHandler get) : ApiControllerBase
{
    [HttpGet("{policyId}"), EndpointName("getPolicy")]
    [ProducesResponseType<PolicyResponse>(200)]
    public ActionResult<PolicyResponse> Get(Guid policyId) => PolicyResponseMapper.FromResult(get.Handle(policyId));
}
