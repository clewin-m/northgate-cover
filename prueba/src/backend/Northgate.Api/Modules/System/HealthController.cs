using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.System.Contracts;
using Northgate.Application.Shared;

namespace Northgate.Api.Modules.System;

[Route("api/health")]
public sealed class HealthController(IPersistenceHealthCheck persistence) : ApiControllerBase
{
    [HttpGet, EndpointName("getHealth")]
    [ProducesResponseType<HealthResponse>(200)]
    public ActionResult<HealthResponse> Get() { persistence.Check(); return new HealthResponse("healthy"); }
}
