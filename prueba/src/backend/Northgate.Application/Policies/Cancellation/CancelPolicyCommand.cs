namespace Northgate.Application.Policies.Cancellation;

public sealed record CancelPolicyCommand(Guid PolicyId, DateOnly EffectiveDate, string Reason, int ExpectedVersion);
