namespace Northgate.Api.Common.Validation;

public static class InputPatterns
{
    public const string InsuredValue = @"^(?:(?:[1-9][0-9]{4,5}|1[0-9]{6})\.[0-9]{2}|2000000\.00)$";
    public const string Nonblank = @"^[\s\S]*\S[\s\S]*$";
}
