using System.Globalization;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Entity.Rules;

namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>
    /// One version of the quote review rule (R07, BR-R). Versions are append-only:
    /// a change creates a new version; the latest one is in force.
    /// </summary>
    public class ReviewRuleVersion
    {
        public const decimal InitialMaxInsuredValueWithoutReview = 1_000_000.00m;
        public const decimal InitialHighRiskMaxInsuredValueWithoutReview = 500_000.00m;

        private ReviewRuleVersion()
        {
        }

        private ReviewRuleVersion(
            int version,
            decimal maxInsuredValueWithoutReview,
            IEnumerable<BusinessType> highRiskBusinessTypes,
            decimal highRiskMaxInsuredValueWithoutReview,
            string createdBy,
            DateTime createdAtUtc,
            string reason)
        {
            EnsureThreshold(maxInsuredValueWithoutReview, "maxInsuredValueWithoutReview");
            EnsureThreshold(highRiskMaxInsuredValueWithoutReview, "highRiskMaxInsuredValueWithoutReview");
            Guard.Required(reason, "reason", 500);

            Version = version;
            MaxInsuredValueWithoutReview = maxInsuredValueWithoutReview;
            HighRiskBusinessTypes = highRiskBusinessTypes.Distinct().OrderBy(t => t).ToList();
            HighRiskMaxInsuredValueWithoutReview = highRiskMaxInsuredValueWithoutReview;
            CreatedBy = Guard.Required(createdBy, "createdBy", 100);
            CreatedAtUtc = createdAtUtc;
            Reason = reason.Trim();
        }

        public int Id { get; private set; }

        public int Version { get; private set; }

        public decimal MaxInsuredValueWithoutReview { get; private set; }

        public List<BusinessType> HighRiskBusinessTypes { get; private set; } = new();

        public decimal HighRiskMaxInsuredValueWithoutReview { get; private set; }

        public string CreatedBy { get; private set; } = string.Empty;

        public DateTime CreatedAtUtc { get; private set; }

        public string Reason { get; private set; } = string.Empty;

        /// <summary>BR-R2: version 1, seeded.</summary>
        public static ReviewRuleVersion Initial(DateTime createdAtUtc) =>
            new(1,
                InitialMaxInsuredValueWithoutReview,
                new[] { BusinessType.Restaurant, BusinessType.Workshop },
                InitialHighRiskMaxInsuredValueWithoutReview,
                "system",
                createdAtUtc,
                "Initial rule");

        /// <summary>BR-R5 / BR-R6: creates the next version; this version is never modified.</summary>
        public ReviewRuleVersion CreateNextVersion(
            decimal maxInsuredValueWithoutReview,
            IEnumerable<BusinessType> highRiskBusinessTypes,
            decimal highRiskMaxInsuredValueWithoutReview,
            string createdBy,
            DateTime createdAtUtc,
            string reason) =>
            new(Version + 1, maxInsuredValueWithoutReview, highRiskBusinessTypes, highRiskMaxInsuredValueWithoutReview, createdBy, createdAtUtc, reason);

        /// <summary>BR-R1: every reason that applies; empty when no review is required.</summary>
        public IReadOnlyList<string> Evaluate(BusinessType businessType, decimal insuredValue)
        {
            var reasons = new List<string>();

            if (insuredValue > MaxInsuredValueWithoutReview)
            {
                reasons.Add($"Insured value above {Money(MaxInsuredValueWithoutReview)}");
            }

            if (HighRiskBusinessTypes.Contains(businessType) && insuredValue > HighRiskMaxInsuredValueWithoutReview)
            {
                reasons.Add($"{BusinessTypes.DisplayName(businessType)} with insured value above {Money(HighRiskMaxInsuredValueWithoutReview)}");
            }

            return reasons;
        }

        /// <summary>Human-readable description shown to the agent (R07 "make it visible").</summary>
        public string Description
        {
            get
            {
                var text = $"Review is required when the insured value is above {Money(MaxInsuredValueWithoutReview)}";
                if (HighRiskBusinessTypes.Count > 0)
                {
                    var types = string.Join(" or ", HighRiskBusinessTypes.Select(BusinessTypes.DisplayName));
                    text += $", or above {Money(HighRiskMaxInsuredValueWithoutReview)} for {types}";
                }

                return text + ".";
            }
        }

        private static string Money(decimal amount) => amount.ToString("N2", CultureInfo.InvariantCulture);

        private static void EnsureThreshold(decimal value, string field)
        {
            if (value < PremiumCalculator.MinInsuredValue || value > PremiumCalculator.MaxInsuredValue)
            {
                throw DomainErrors.Validation(field, "Threshold must be between 10,000.00 and 2,000,000.00.");
            }
        }
    }
}
