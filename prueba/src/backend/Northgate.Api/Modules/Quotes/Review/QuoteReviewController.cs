using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Quotes.Contracts;
using Northgate.Api.Modules.Quotes.Mapping;
using Northgate.Application.Quotes.Review;

namespace Northgate.Api.Modules.Quotes.Review;

[Route("api/quotes/{quoteId}/review")]
public sealed class QuoteReviewController(ReviewQuoteHandler review) : ApiControllerBase
{
    [HttpPost, EndpointName("reviewQuote")]
    [ProducesResponseType<QuoteResponse>(200)]
    public ActionResult<QuoteResponse> Review(Guid quoteId, ReviewQuoteRequest request) =>
        QuoteResponseMapper.FromResult(review.Handle(new ReviewQuoteCommand(quoteId, request.Decision, request.Reason)));
}
