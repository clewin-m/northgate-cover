namespace Northgate.Domain.Shared;

public static class RequiredText
{
    public static string Normalize(string? value, int maximum, string field)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maximum)
            throw DomainRuleException.Invalid(field, $"Enter a nonblank value of at most {maximum} characters.");
        return value.Trim();
    }
}
