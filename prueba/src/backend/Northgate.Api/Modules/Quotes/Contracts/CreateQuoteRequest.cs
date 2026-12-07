using System.ComponentModel.DataAnnotations;
using Northgate.Api.Common.Validation;
using Northgate.Domain.Businesses;

namespace Northgate.Api.Modules.Quotes.Contracts;

public sealed class CreateQuoteRequest
{
    [Required, StringLength(200, MinimumLength = 1), RegularExpression(InputPatterns.Nonblank, ErrorMessage = "Enter a nonblank business name.")]
    public required string BusinessName { get; init; }
    public required BusinessType BusinessType { get; init; }
    [Required, RegularExpression(InputPatterns.InsuredValue, ErrorMessage = "Enter an insured value between EUR 10,000.00 and EUR 2,000,000.00 with two decimals.")]
    public required string InsuredValue { get; init; }
    public required DateOnly StartDate { get; init; }
}
