using Northgate.Domain.Policies;
namespace Northgate.Application.Policies.Persistence;
public interface IPolicyReader { Policy? Find(Guid id); }
