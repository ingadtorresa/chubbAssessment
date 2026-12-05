namespace Northgate.Policies.Application.DTO
{
    public sealed record PagedResultDto<T>
    {
        public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
    }

    /// <summary>A version of the review rule (api-contract.md E12–E14).</summary>
    public sealed record ReviewRuleDto
    {
        public int Version { get; init; }
        public decimal MaxInsuredValueWithoutReview { get; init; }
        public IReadOnlyList<string> HighRiskBusinessTypes { get; init; } = Array.Empty<string>();
        public decimal HighRiskMaxInsuredValueWithoutReview { get; init; }
        /// <summary>Human-readable rule shown to the agent.</summary>
        public string Description { get; init; } = string.Empty;
        public string CreatedBy { get; init; } = string.Empty;
        public DateTime CreatedAtUtc { get; init; }
        public string Reason { get; init; } = string.Empty;
    }

    public sealed record BusinessTypeDto
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public decimal RatePerThousand { get; init; }
    }

    public sealed record JurisdictionDto
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string TimeZone { get; init; } = string.Empty;
        /// <summary>Today's date in the jurisdiction's time zone.</summary>
        public DateOnly Today { get; init; }
    }

    public sealed record LimitsDto
    {
        public decimal MinInsuredValue { get; init; }
        public decimal MaxInsuredValue { get; init; }
        public int MaxStartDateDaysAhead { get; init; }
        public int QuoteValidityDays { get; init; }
        public decimal MinimumAnnualPremium { get; init; }
        public decimal LargeValueThreshold { get; init; }
        public int LargeValueLoadingPercent { get; init; }
    }

    /// <summary>Reference data for the frontend (api-contract.md E1).</summary>
    public sealed record CatalogsDto
    {
        public IReadOnlyList<BusinessTypeDto> BusinessTypes { get; init; } = Array.Empty<BusinessTypeDto>();
        public IReadOnlyList<JurisdictionDto> Jurisdictions { get; init; } = Array.Empty<JurisdictionDto>();
        public LimitsDto Limits { get; init; } = new();
    }
}
