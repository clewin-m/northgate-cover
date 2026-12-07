using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Errors;

namespace Northgate.Api.Common.Controllers;

[ApiController]
[ProducesResponseType<ApiProblem>(400, "application/problem+json")]
[ProducesResponseType<ApiProblem>(404, "application/problem+json")]
[ProducesResponseType<ApiProblem>(409, "application/problem+json")]
[ProducesResponseType<ApiProblem>(500, "application/problem+json")]
[ProducesResponseType<ApiProblem>(503, "application/problem+json")]
public abstract class ApiControllerBase : ControllerBase;
