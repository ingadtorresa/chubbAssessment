namespace Northgate.Policies.Application.DTO
{
    /// <summary>R01 — request to create a quote.</summary>
    public sealed record CreateQuoteRequest
    {
        /// <summary>Business name, 2–200 characters.</summary>
        /// <example>La Bella Restaurant</example>
        public string? BusinessName { get; init; }

        /// <summary>Office, RetailShop, Restaurant or Workshop.</summary>
        /// <example>Restaurant</example>
        public string? BusinessType { get; init; }

        /// <summary>EUR, between 10,000.00 and 2,000,000.00.</summary>
        /// <example>600000.00</example>
        public decimal? InsuredValue { get; init; }

        /// <summary>From today to today + 60 days, in the jurisdiction's time zone.</summary>
        /// <example>2026-12-15</example>
        public DateOnly? StartDate { get; init; }

        /// <summary>Jurisdiction code from GET /api/catalogs.</summary>
        /// <example>ES</example>
        public string? Jurisdiction { get; init; }
    }

    /// <summary>R07 — approve or reject a quote under review.</summary>
    public sealed record ReviewQuoteRequest
    {
        /// <summary>Why the decision was taken, 1–500 characters.</summary>
        /// <example>Premises inspected.</example>
        public string? Comment { get; init; }
    }

    /// <summary>R03 — change the insured value of an active policy.</summary>
    public sealed record EndorsePolicyRequest
    {
        /// <summary>EUR, between 10,000.00 and 2,000,000.00, different from the current one.</summary>
        /// <example>700000.00</example>
        public decimal? NewInsuredValue { get; init; }

        /// <summary>Today or later, within the term, not before the latest change.</summary>
        /// <example>2027-06-01</example>
        public DateOnly? EffectiveDate { get; init; }

        /// <summary>Why, 1–500 characters.</summary>
        /// <example>Customer added a second dining room</example>
        public string? Reason { get; init; }
    }

    /// <summary>R04 — cancel an active policy.</summary>
    public sealed record CancelPolicyRequest
    {
        /// <summary>Today or later, within the term, not before the latest change.</summary>
        /// <example>2027-09-01</example>
        public DateOnly? EffectiveDate { get; init; }

        /// <summary>Why, 1–500 characters.</summary>
        /// <example>Business closed</example>
        public string? Reason { get; init; }
    }

    /// <summary>R07 — create a new version of the review rule.</summary>
    public sealed record ChangeReviewRuleRequest
    {
        /// <summary>Above this insured value every quote requires review.</summary>
        /// <example>800000.00</example>
        public decimal? MaxInsuredValueWithoutReview { get; init; }

        /// <summary>Business types with a lower threshold. May be empty.</summary>
        /// <example>["Restaurant", "Workshop"]</example>
        public IReadOnlyList<string>? HighRiskBusinessTypes { get; init; }

        /// <summary>Above this insured value high-risk business types require review.</summary>
        /// <example>400000.00</example>
        public decimal? HighRiskMaxInsuredValueWithoutReview { get; init; }

        /// <summary>Why the rule changes, 1–500 characters.</summary>
        /// <example>Underwriting tightened limits for 2027</example>
        public string? Reason { get; init; }
    }
}
