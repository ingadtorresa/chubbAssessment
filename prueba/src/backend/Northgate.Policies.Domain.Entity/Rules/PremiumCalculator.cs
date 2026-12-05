using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Domain.Entity.Rules
{
    public sealed record PremiumCalculation(
        decimal RatePerThousand,
        bool LargeValueLoadingApplied,
        bool MinimumPremiumApplied,
        decimal AnnualPremium);

    /// <summary>Annual premium rating rules (requirements.md BR-P).</summary>
    public static class PremiumCalculator
    {
        public const decimal MinInsuredValue = 10_000.00m;
        public const decimal MaxInsuredValue = 2_000_000.00m;
        public const decimal LargeValueThreshold = 500_000.00m;
        public const decimal LargeValueLoadingFactor = 1.10m;
        public const int LargeValueLoadingPercent = 10;
        public const decimal MinimumAnnualPremium = 150.00m;

        public static PremiumCalculation Calculate(BusinessType businessType, decimal insuredValue)
        {
            EnsureValidInsuredValue(insuredValue, "insuredValue");

            var rate = BusinessTypes.RatePerThousand(businessType);

            // BR-P1: base premium, full decimal precision (no intermediate rounding).
            var premium = insuredValue / 1000m * rate;

            // BR-P2: loading only when strictly above the threshold.
            var loadingApplied = insuredValue > LargeValueThreshold;
            if (loadingApplied)
            {
                premium *= LargeValueLoadingFactor;
            }

            // BR-P3: any fraction of a cent rounds up.
            premium = CeilingToCent(premium);

            // BR-P4: never below the minimum.
            var minimumApplied = premium < MinimumAnnualPremium;
            if (minimumApplied)
            {
                premium = MinimumAnnualPremium;
            }

            return new PremiumCalculation(rate, loadingApplied, minimumApplied, premium);
        }

        /// <summary>BR-P6: between 10,000.00 and 2,000,000.00 inclusive, at most two decimals.</summary>
        public static void EnsureValidInsuredValue(decimal insuredValue, string field)
        {
            if (insuredValue < MinInsuredValue || insuredValue > MaxInsuredValue)
            {
                throw DomainErrors.Validation(field, "Insured value must be between 10,000.00 and 2,000,000.00.");
            }

            if (decimal.Round(insuredValue, 2) != insuredValue)
            {
                throw DomainErrors.Validation(field, "Insured value must have at most two decimals.");
            }
        }

        private static decimal CeilingToCent(decimal amount) => Math.Ceiling(amount * 100m) / 100m;
    }
}
