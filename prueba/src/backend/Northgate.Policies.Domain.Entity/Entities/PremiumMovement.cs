using Northgate.Policies.Domain.Entity.Enums;

namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>
    /// Any increase or decrease of the premium of a policy: issue, endorsement or cancellation.
    /// Records who, when and why, and is never modified (NFR1). Positive = charge, negative = refund.
    /// </summary>
    public class PremiumMovement
    {
        private PremiumMovement()
        {
        }

        internal PremiumMovement(MovementType type, DateOnly effectiveDate, decimal amount, int policyVersion,
            string recordedBy, DateTime recordedAtUtc, string reason)
        {
            Type = type;
            EffectiveDate = effectiveDate;
            Amount = amount;
            PolicyVersion = policyVersion;
            RecordedBy = recordedBy;
            RecordedAtUtc = recordedAtUtc;
            Reason = reason;
        }

        public int Id { get; private set; }

        public int PolicyId { get; private set; }

        public MovementType Type { get; private set; }

        public DateOnly EffectiveDate { get; private set; }

        public decimal Amount { get; private set; }

        /// <summary>Policy version the movement belongs to.</summary>
        public int PolicyVersion { get; private set; }

        public string RecordedBy { get; private set; } = string.Empty;

        public DateTime RecordedAtUtc { get; private set; }

        public string Reason { get; private set; } = string.Empty;
    }
}
