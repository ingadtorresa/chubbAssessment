namespace Northgate.Policies.Domain.Entity.Rules
{
    /// <summary>Proration of annual amounts by days (requirements.md BR-PR).</summary>
    public static class Proration
    {
        /// <summary>
        /// BR-PR4: multiply first, divide second, round once to two decimals, half away from zero.
        /// </summary>
        public static decimal Prorate(decimal annualAmount, int daysRemaining, int termDays)
        {
            if (termDays <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(termDays), termDays, "Term days must be positive.");
            }

            if (daysRemaining < 0 || daysRemaining > termDays)
            {
                throw new ArgumentOutOfRangeException(nameof(daysRemaining), daysRemaining, "Days remaining must be within the term.");
            }

            return Math.Round(annualAmount * daysRemaining / termDays, 2, MidpointRounding.AwayFromZero);
        }
    }
}
