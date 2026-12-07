using Northgate.Domain.Policies;
namespace Northgate.Application.Policies.Persistence;
public interface IPolicyRepository
{
    Policy? GetForUpdate(Guid id);
    void Add(Policy policy);
    void UpdateWithHistory(Policy policy, int previousVersion);
}
