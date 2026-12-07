using Northgate.Application.Policies.Issuance;
using Northgate.Application.Policies.Persistence;
using Northgate.Application.Quotes.Persistence;
using Northgate.Application.Quotes.Review;

namespace Northgate.Application.Persistence;

public interface IInsuranceUnitOfWork : IDisposable
{
    IQuoteRepository Quotes { get; }
    IReviewDecisionRepository Reviews { get; }
    IPolicyRepository Policies { get; }
    IPolicyNumberGenerator PolicyNumbers { get; }
    void Commit();
}
