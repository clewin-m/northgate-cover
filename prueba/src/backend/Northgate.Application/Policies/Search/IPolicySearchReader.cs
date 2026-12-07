using Northgate.Domain.Policies;

namespace Northgate.Application.Policies.Search;

public interface IPolicySearchReader
{
    PolicySearchPage Search(PolicySearchQuery query, DateOnly businessDate);
}

