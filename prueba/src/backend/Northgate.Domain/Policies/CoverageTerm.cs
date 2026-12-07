namespace Northgate.Domain.Policies;

public sealed record CoverageTerm
{
    public DateOnly StartDate { get; }
    public DateOnly EndDateExclusive { get; }
    public DateOnly EndDate => EndDateExclusive.AddDays(-1);

    private CoverageTerm(DateOnly startDate, DateOnly endDateExclusive)
    {
        if (endDateExclusive <= startDate)
            throw new ArgumentOutOfRangeException(nameof(endDateExclusive), "The term must end after it starts.");
        StartDate = startDate;
        EndDateExclusive = endDateExclusive;
    }

    public static CoverageTerm AnnualFrom(DateOnly startDate) => new(startDate, startDate.AddYears(1));
    public static CoverageTerm FromDates(DateOnly startDate, DateOnly endDateExclusive) => new(startDate, endDateExclusive);
}
