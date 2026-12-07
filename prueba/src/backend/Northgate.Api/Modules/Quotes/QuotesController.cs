using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Northgate.Api.Common.Controllers;
using Northgate.Api.Modules.Quotes.Contracts;
using Northgate.Api.Modules.Quotes.Mapping;
using Northgate.Application.Quotes.Create;
using Northgate.Application.Quotes.Get;

namespace Northgate.Api.Modules.Quotes;

[Route("api/quotes")]
public sealed class QuotesController(CreateQuoteHandler create, GetQuoteHandler get) : ApiControllerBase
{
    [HttpPost, EndpointName("createQuote")]
    [ProducesResponseType<QuoteResponse>(201)]
    public ActionResult<QuoteResponse> Create(CreateQuoteRequest request)
    {
        var result = create.Handle(new CreateQuoteCommand(request.BusinessName, request.BusinessType,
            decimal.Parse(request.InsuredValue, CultureInfo.InvariantCulture), request.StartDate));
        var response = QuoteResponseMapper.FromResult(result);
        return Created($"/api/quotes/{response.Id}", response);
    }

    [HttpGet("{quoteId}"), EndpointName("getQuote")]
    [ProducesResponseType<QuoteResponse>(200)]
    public ActionResult<QuoteResponse> Get(Guid quoteId) => QuoteResponseMapper.FromResult(get.Handle(quoteId));
}
