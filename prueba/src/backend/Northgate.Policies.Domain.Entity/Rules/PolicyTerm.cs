namespace Northgate.Policies.Domain.Entity.Rules
{
    /// <summary>Policy term of 12 months (requirements.md BR-T).</summary>
    public readonly record struct PolicyTerm(DateOnly StartDate, DateOnly EndDate)
    {
        /// <summary>
        /// BR-T1: ends the day before the same calendar date one year later.
        /// A 29 February start uses 28 February as "the same date" (A10), so it ends on 27 February.
        /// </summary>
        public static PolicyTerm FromStartDate(DateOnly startDate) =>
            new(startDate, startDate.AddYears(1).AddDays(-1));

        /// <summary>BR-T2: 365 or 366.</summary>
        public int Days => EndDate.DayNumber - StartDate.DayNumber + 1;

        public bool Contains(DateOnly date) => date >= StartDate && date <= EndDate;

        /// <summary>BR-PR1: the effective day counts as remaining.</summary>
        public int DaysRemainingFrom(DateOnly effectiveDate) => EndDate.DayNumber - effectiveDate.DayNumber + 1;
    }
}
