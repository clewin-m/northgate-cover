namespace Northgate.Application.Policies.Endorsement;
public sealed record EndorsePolicyCommand(Guid PolicyId, decimal InsuredValue, DateOnly EffectiveDate, string Reason, int ExpectedVersion);
