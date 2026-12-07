using System.ComponentModel.DataAnnotations;
using Northgate.Api.Common.Validation;
using Northgate.Domain.Quotes.Review;

namespace Northgate.Api.Modules.Quotes.Contracts;

public sealed class ReviewQuoteRequest
{
    public required ReviewOutcome Decision { get; init; }
    [Required, StringLength(500, MinimumLength = 1), RegularExpression(InputPatterns.Nonblank, ErrorMessage = "Enter a nonblank review reason.")]
    public required string Reason { get; init; }
}
