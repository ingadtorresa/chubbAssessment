namespace Northgate.Policies.Application.DTO
{
    public sealed record RatingDto
    {
        public decimal RatePerThousand { get; init; }
        public bool LargeValueLoadingApplied { get; init; }
        public bool MinimumPremiumApplied { get; init; }
    }

    public sealed record ReviewDto
    {
        /// <example>Approved</example>
        public string Decision { get; init; } = string.Empty;
        public string DecidedBy { get; init; } = string.Empty;
        public DateTime DecidedAtUtc { get; init; }
        public string Comment { get; init; } = string.Empty;
    }

    /// <summary>A quote (api-contract.md E2/E4).</summary>
    public sealed record QuoteDto
    {
        /// <example>Q-000001</example>
        public string QuoteNumber { get; init; } = string.Empty;
        public string BusinessName { get; init; } = string.Empty;
        public string BusinessType { get; init; } = string.Empty;
        public decimal InsuredValue { get; init; }
        public string Jurisdiction { get; init; } = string.Empty;
        public string TimeZone { get; init; } = string.Empty;
        public DateOnly StartDate { get; init; }
        public DateOnly EndDate { get; init; }
        public decimal AnnualPremium { get; init; }
        public RatingDto Rating { get; init; } = new();
        public DateOnly CreatedOn { get; init; }
        public DateOnly ValidUntil { get; init; }
        public string CreatedBy { get; init; } = string.Empty;
        public DateTime CreatedAtUtc { get; init; }
        /// <summary>PendingReview, ReadyToIssue, Issued, Rejected or Expired.</summary>
        public string Status { get; init; } = string.Empty;
        public bool RequiresReview { get; init; }
        public IReadOnlyList<string> ReviewReasons { get; init; } = Array.Empty<string>();
        public int ReviewRuleVersion { get; init; }
        public ReviewDto? Review { get; init; }
        public string? PolicyNumber { get; init; }
    }

    /// <summary>A row of the quote list (api-contract.md E3).</summary>
    public sealed record QuoteSummaryDto
    {
        public string QuoteNumber { get; init; } = string.Empty;
        public string BusinessName { get; init; } = string.Empty;
        public string BusinessType { get; init; } = string.Empty;
        public decimal InsuredValue { get; init; }
        public decimal AnnualPremium { get; init; }
        public string Jurisdiction { get; init; } = string.Empty;
        public DateOnly StartDate { get; init; }
        public DateOnly ValidUntil { get; init; }
        public string Status { get; init; } = string.Empty;
        public string CreatedBy { get; init; } = string.Empty;
    }
}
