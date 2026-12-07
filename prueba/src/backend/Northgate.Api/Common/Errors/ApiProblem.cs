using System.Text.Json.Serialization;

namespace Northgate.Api.Common.Errors;

public sealed record ApiProblem(Uri Type, string Title, int Status, string Detail,
    [property: JsonConverter(typeof(JsonStringEnumConverter<ErrorCode>))] ErrorCode Code, string TraceId,
    Dictionary<string, string[]> Errors, Guid? ExistingPolicyId = null);
