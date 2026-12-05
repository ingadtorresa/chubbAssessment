using Northgate.Policies.Domain.Entity.Enums;

namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>A version of a policy (R05). Append-only (NFR1).</summary>
    public class PolicyVersion
    {
        private PolicyVersion()
        {
        }

        internal PolicyVersion(int versionNumber, VersionType type, DateOnly effectiveDate, decimal insuredValue,
            decimal annualPremium, string recordedBy, DateTime recordedAtUtc)
        {
            VersionNumber = versionNumber;
            Type = type;
            EffectiveDate = effectiveDate;
            InsuredValue = insuredValue;
            AnnualPremium = annualPremium;
            RecordedBy = recordedBy;
            RecordedAtUtc = recordedAtUtc;
        }

        public int Id { get; private set; }

        public int PolicyId { get; private set; }

        public int VersionNumber { get; private set; }

        public VersionType Type { get; private set; }

        public DateOnly EffectiveDate { get; private set; }

        public decimal InsuredValue { get; private set; }

        public decimal AnnualPremium { get; private set; }

        public string RecordedBy { get; private set; } = string.Empty;

        public DateTime RecordedAtUtc { get; private set; }
    }
}
