using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Policies.Mapping;
using Northgate.Application.Policies.Endorsement;
namespace Northgate.Api.Modules.Policies.Endorsement;
[Route("api/policies/{policyId}/endorsements")]
public sealed class PolicyEndorsementController(EndorsePolicyHandler endorse) : ApiControllerBase
{
    [HttpPost, EndpointName("endorsePolicy")]
    [ProducesResponseType<PolicyResponse>(200)]
    public ActionResult<PolicyResponse> Endorse(Guid policyId, EndorsePolicyRequest request) =>
        PolicyResponseMapper.FromResult(endorse.Handle(new EndorsePolicyCommand(policyId,
            decimal.Parse(request.InsuredValue, CultureInfo.InvariantCulture), request.EffectiveDate, request.Reason, request.ExpectedVersion)));
}
