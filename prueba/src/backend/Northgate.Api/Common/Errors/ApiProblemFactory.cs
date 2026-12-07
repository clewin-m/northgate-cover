using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Northgate.Api.Common.Errors;

internal static class ApiProblemFactory
{
    public static ApiProblem Create(HttpContext context, ErrorCode code, int status, string detail,
        IReadOnlyDictionary<string, string[]>? errors = null, Guid? existingPolicyId = null)
    {
        var name = code.ToString().ToLowerInvariant();
        var title = name.Replace('_', ' ');
        return new ApiProblem(new Uri($"urn:northgate-cover:problem:{name.Replace('_', '-')}"),
            char.ToUpperInvariant(title[0]) + title[1..], status, detail, code, context.TraceIdentifier,
            errors?.ToDictionary(pair => pair.Key, pair => pair.Value) ?? [], existingPolicyId);
    }

    public static IActionResult InvalidModelState(ActionContext context)
    {
        var errors = new Dictionary<string, string[]>();
        foreach (var (field, entry) in context.ModelState)
        {
            if (entry.Errors.Count == 0) continue;
            var key = field.StartsWith('$') ? field.TrimStart('$', '.') : JsonNamingPolicy.CamelCase.ConvertName(field);
            if (string.IsNullOrWhiteSpace(key)) key = "request";
            errors[key] = entry.Errors.Select(error => error.Exception is not null || string.IsNullOrWhiteSpace(error.ErrorMessage)
                ? "Send valid JSON with all required fields and supported values." : error.ErrorMessage).ToArray();
        }
        return new ObjectResult(Create(context.HttpContext, ErrorCode.VALIDATION_FAILED, 400,
            "Correct the highlighted fields and try again.", errors))
        {
            StatusCode = 400,
            ContentTypes = { "application/problem+json" }
        };
    }
}
