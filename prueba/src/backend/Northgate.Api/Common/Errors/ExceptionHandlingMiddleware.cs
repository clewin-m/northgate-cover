using Northgate.Api.Common.Serialization;
using Northgate.Application.Policies.Issuance;
using Northgate.Application.Shared;
using Northgate.Domain.Shared;

namespace Northgate.Api.Common.Errors;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
            if (context.Response.StatusCode >= 400 && !context.Response.HasStarted)
            {
                var code = context.Response.StatusCode switch
                {
                    404 => ErrorCode.RESOURCE_NOT_FOUND,
                    405 => ErrorCode.METHOD_NOT_ALLOWED,
                    415 => ErrorCode.UNSUPPORTED_MEDIA_TYPE,
                    _ => ErrorCode.VALIDATION_FAILED
                };
                await Write(context, ApiProblemFactory.Create(context, code, context.Response.StatusCode,
                    "Check the request URL, method, and JSON content type."));
            }
        }
        catch (DomainRuleException exception)
        {
            await Write(context, ApiProblemFactory.Create(context, Enum.Parse<ErrorCode>(exception.Code),
                exception.Code == "VALIDATION_FAILED" ? 400 : 409, exception.Message, exception.FieldErrors, exception.ExistingPolicyId));
        }
        catch (ResourceNotFoundException exception)
        {
            await Write(context, ApiProblemFactory.Create(context, Enum.Parse<ErrorCode>(exception.Code), 404, exception.Message));
        }
        catch (DuplicatePolicyException exception)
        {
            await Write(context, ApiProblemFactory.Create(context, ErrorCode.QUOTE_ALREADY_ISSUED, 409,
                exception.Message, existingPolicyId: exception.ExistingPolicyId));
        }
        catch (PersistenceUnavailableException exception)
        {
            await Write(context, ApiProblemFactory.Create(context,
                exception.IsBusy ? ErrorCode.PERSISTENCE_BUSY : ErrorCode.SERVICE_UNAVAILABLE, 503, exception.Message));
        }
        catch (BadHttpRequestException)
        {
            await Write(context, ApiProblemFactory.Create(context, ErrorCode.VALIDATION_FAILED, 400,
                "Check the request fields and JSON format.", new Dictionary<string, string[]> { ["request"] = ["Send valid JSON with all required fields and supported values."] }));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Request failed with trace {TraceId}", context.TraceIdentifier);
            await Write(context, ApiProblemFactory.Create(context, ErrorCode.INTERNAL_ERROR, 500,
                "The request could not be completed. Try again or quote the request reference."));
        }
    }

    private static Task Write(HttpContext context, ApiProblem problem)
    {
        context.Response.StatusCode = problem.Status;
        return context.Response.WriteAsJsonAsync(problem, ApiJson.Options, "application/problem+json");
    }
}
