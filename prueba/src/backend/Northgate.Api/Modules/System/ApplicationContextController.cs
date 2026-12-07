using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.System.Contracts;
using Northgate.Application.System;

namespace Northgate.Api.Modules.System;

[Route("api/context")]
public sealed class ApplicationContextController(GetApplicationContextHandler get) : ApiControllerBase
{
    [HttpGet, EndpointName("getApplicationContext")]
    [ProducesResponseType<ApplicationContextResponse>(200)]
    public ActionResult<ApplicationContextResponse> Get()
    {
        var value = get.Handle();
        return new ApplicationContextResponse(value.ServerTime, value.BusinessDate, "UTC", value.BusinessDate,
            value.BusinessDate.AddDays(60), "EUR", new ReviewRuleResponse(value.ReviewRuleId, value.ReviewThreshold.ToString(), "greaterThan"));
    }
}
