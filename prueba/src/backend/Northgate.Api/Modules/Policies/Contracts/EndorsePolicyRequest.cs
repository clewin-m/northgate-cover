using System.ComponentModel.DataAnnotations;
using Northgate.Api.Common.Validation;
namespace Northgate.Api.Modules.Policies.Contracts;
public sealed class EndorsePolicyRequest
{
    [Required, RegularExpression(InputPatterns.InsuredValue, ErrorMessage = "Enter an insured value between EUR 10,000.00 and EUR 2,000,000.00 with two decimals.")]
    public required string InsuredValue { get; init; }
    public required DateOnly EffectiveDate { get; init; }
    [Required, StringLength(500, MinimumLength = 1), RegularExpression(InputPatterns.Nonblank, ErrorMessage = "Enter a nonblank reason for the change.")]
    public required string Reason { get; init; }
    [Range(1, int.MaxValue)]
    public required int ExpectedVersion { get; init; }
}
