using System.ComponentModel.DataAnnotations;
using Northgate.Api.Common.Validation;

namespace Northgate.Api.Modules.Policies.Contracts;

public sealed class CancelPolicyRequest
{
    public required DateOnly EffectiveDate { get; init; }
    [Required, StringLength(500, MinimumLength = 1), RegularExpression(InputPatterns.Nonblank, ErrorMessage = "Enter a nonblank reason for cancellation.")]
    public required string Reason { get; init; }
    [Range(1, int.MaxValue)]
    public required int ExpectedVersion { get; init; }
}
