namespace Northgate.Application.Shared;
public sealed class PersistenceUnavailableException(bool isBusy, Exception innerException)
    : Exception(isBusy ? "The data store is busy. Try again shortly." : "Persistence is unavailable. Try again shortly.", innerException)
{
    public bool IsBusy { get; } = isBusy;
}
