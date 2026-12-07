using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Policies.Mapping;
using Northgate.Application.Policies.Cancellation;

namespace Northgate.Api.Modules.Policies.Cancellation;

[Route("api/policies/{policyId}/cancellations")]
public sealed class PolicyCancellationController(CancelPolicyHandler cancel) : ApiControllerBase
{
    [HttpPost, EndpointName("cancelPolicy")]
    [ProducesResponseType<PolicyResponse>(200)]
    public ActionResult<PolicyResponse> Cancel(Guid policyId, CancelPolicyRequest request) =>
        PolicyResponseMapper.FromResult(cancel.Handle(new CancelPolicyCommand(policyId,
            request.EffectiveDate, request.Reason, request.ExpectedVersion)));
}
