namespace Northgate.Policies.Application.DTO
{
    public sealed record PolicyVersionDto
    {
        public int VersionNumber { get; init; }
        /// <example>Endorsement</example>
        public string Type { get; init; } = string.Empty;
        public DateOnly EffectiveDate { get; init; }
        public decimal InsuredValue { get; init; }
        public decimal AnnualPremium { get; init; }
        public string RecordedBy { get; init; } = string.Empty;
        public DateTime RecordedAtUtc { get; init; }
    }

    /// <summary>A premium movement: positive = charge, negative = refund.</summary>
    public sealed record PremiumMovementDto
    {
        /// <example>Endorsement</example>
        public string Type { get; init; } = string.Empty;
        public DateOnly EffectiveDate { get; init; }
        public decimal Amount { get; init; }
        public int PolicyVersion { get; init; }
        public string RecordedBy { get; init; } = string.Empty;
        public DateTime RecordedAtUtc { get; init; }
        public string Reason { get; init; } = string.Empty;
    }

    /// <summary>A policy with its history (api-contract.md E9).</summary>
    public sealed record PolicyDetailDto
    {
        /// <example>NGC-2026-000001</example>
        public string PolicyNumber { get; init; } = string.Empty;
        public string QuoteNumber { get; init; } = string.Empty;
        public string BusinessName { get; init; } = string.Empty;
        public string BusinessType { get; init; } = string.Empty;
        public string Jurisdiction { get; init; } = string.Empty;
        public string TimeZone { get; init; } = string.Empty;
        public DateOnly StartDate { get; init; }
        public DateOnly EndDate { get; init; }
        public int TermDays { get; init; }
        /// <summary>Active, Cancelled or Expired.</summary>
        public string Status { get; init; } = string.Empty;
        public DateOnly? CancellationEffectiveDate { get; init; }
        public decimal CurrentInsuredValue { get; init; }
        /// <summary>Annual premium of the latest version.</summary>
        public decimal PremiumInForce { get; init; }
        /// <summary>Sum of all premium movements.</summary>
        public decimal NetPremium { get; init; }
        public string IssuedBy { get; init; } = string.Empty;
        public DateTime IssuedAtUtc { get; init; }
        public IReadOnlyList<PolicyVersionDto> Versions { get; init; } = Array.Empty<PolicyVersionDto>();
        public IReadOnlyList<PremiumMovementDto> Movements { get; init; } = Array.Empty<PremiumMovementDto>();
    }

    /// <summary>A row of the policy search (api-contract.md E8).</summary>
    public sealed record PolicySummaryDto
    {
        public string PolicyNumber { get; init; } = string.Empty;
        public string BusinessName { get; init; } = string.Empty;
        public string BusinessType { get; init; } = string.Empty;
        public string Jurisdiction { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateOnly StartDate { get; init; }
        public DateOnly EndDate { get; init; }
        public decimal CurrentInsuredValue { get; init; }
        public decimal PremiumInForce { get; init; }
    }
}
