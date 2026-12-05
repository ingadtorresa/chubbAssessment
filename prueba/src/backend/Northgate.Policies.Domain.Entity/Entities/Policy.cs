using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Entity.Rules;

namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>
    /// A contract that covers a business for a term in exchange for a premium.
    /// Issued from a quote (R02), endorsed (R03), cancelled (R04). Its history is append-only (NFR1).
    /// </summary>
    public class Policy
    {
        private readonly List<PolicyVersion> _versions = new();
        private readonly List<PremiumMovement> _movements = new();

        private Policy()
        {
        }

        public int Id { get; private set; }

        public string PolicyNumber { get; private set; } = string.Empty;

        public int QuoteId { get; private set; }

        public string QuoteNumber { get; private set; } = string.Empty;

        public string BusinessName { get; private set; } = string.Empty;

        public BusinessType BusinessType { get; private set; }

        public string Jurisdiction { get; private set; } = string.Empty;

        public string TimeZone { get; private set; } = string.Empty;

        public DateOnly StartDate { get; private set; }

        public DateOnly EndDate { get; private set; }

        /// <summary>D12: 00:00 local time of the day after <see cref="EndDate"/>, in UTC.</summary>
        public DateTime ExpiresAtUtc { get; private set; }

        /// <summary>Stored status: Active or Cancelled. Use <see cref="GetStatus"/> for the effective status.</summary>
        public PolicyStatus Status { get; private set; }

        public DateOnly? CancellationEffectiveDate { get; private set; }

        public string IssuedBy { get; private set; } = string.Empty;

        public DateTime IssuedAtUtc { get; private set; }

        /// <summary>Optimistic concurrency token (NFR5), incremented on every change.</summary>
        public int RowVersion { get; private set; }

        public IReadOnlyList<PolicyVersion> Versions => _versions;

        public IReadOnlyList<PremiumMovement> Movements => _movements;

        public PolicyTerm Term => new(StartDate, EndDate);

        public PolicyVersion CurrentVersion => _versions.MaxBy(v => v.VersionNumber)
            ?? throw new InvalidOperationException("A policy always has at least one version.");

        public decimal CurrentInsuredValue => CurrentVersion.InsuredValue;

        /// <summary>BR-PR5: annual premium of the latest version.</summary>
        public decimal PremiumInForce => CurrentVersion.AnnualPremium;

        /// <summary>Sum of all premium movements.</summary>
        public decimal NetPremium => _movements.Sum(m => m.Amount);

        /// <summary>R02: issues a policy from a quote that can be issued, with the quote's premium.</summary>
        public static Policy IssueFrom(Quote quote, string policyNumber, string issuedBy, DateTime utcNow)
        {
            var agent = Guard.Required(issuedBy, "issuedBy", 100);
            quote.EnsureCanBeIssued(utcNow);

            var policy = new Policy
            {
                PolicyNumber = policyNumber,
                QuoteId = quote.Id,
                QuoteNumber = quote.QuoteNumber,
                BusinessName = quote.BusinessName,
                BusinessType = quote.BusinessType,
                Jurisdiction = quote.Jurisdiction,
                TimeZone = quote.TimeZone,
                StartDate = quote.StartDate,
                EndDate = quote.EndDate,
                ExpiresAtUtc = BusinessCalendar.StartOfDayUtc(quote.EndDate.AddDays(1), quote.TimeZone),
                Status = PolicyStatus.Active,
                IssuedBy = agent,
                IssuedAtUtc = utcNow
            };

            policy._versions.Add(new PolicyVersion(1, VersionType.Issue, quote.StartDate, quote.InsuredValue,
                quote.AnnualPremium, agent, utcNow));
            policy._movements.Add(new PremiumMovement(MovementType.Issue, quote.StartDate, quote.AnnualPremium, 1,
                agent, utcNow, $"Issued from quote {quote.QuoteNumber}"));

            quote.MarkIssued(policyNumber);
            return policy;
        }

        public DateOnly Today(DateTime utcNow) => BusinessCalendar.Today(utcNow, TimeZone);

        public PolicyStatus GetStatus(DateTime utcNow)
        {
            if (Status == PolicyStatus.Cancelled) return PolicyStatus.Cancelled;
            return utcNow >= ExpiresAtUtc ? PolicyStatus.Expired : PolicyStatus.Active;
        }

        /// <summary>
        /// R03: changes the insured value from <paramref name="effectiveDate"/>; records a new version and the
        /// prorated premium movement (BR-PR2), which may be 0.00 (D10).
        /// </summary>
        public PremiumMovement Endorse(decimal newInsuredValue, DateOnly effectiveDate, string reason, string agent,
            DateTime utcNow, ReviewRuleVersion reviewRule)
        {
            var who = Guard.Required(agent, "agent", 100);
            var why = Guard.Required(reason, "reason", 500);
            PremiumCalculator.EnsureValidInsuredValue(newInsuredValue, "newInsuredValue");

            EnsureActive(utcNow);
            EnsureEffectiveDate(effectiveDate, utcNow);

            if (newInsuredValue == CurrentInsuredValue)
            {
                throw DomainErrors.InsuredValueUnchanged();
            }

            // D14: an increase into review territory cannot bypass R07.
            if (newInsuredValue > CurrentInsuredValue)
            {
                var reasons = reviewRule.Evaluate(BusinessType, newInsuredValue);
                if (reasons.Count > 0)
                {
                    throw DomainErrors.EndorsementRequiresReview(reasons);
                }
            }

            var newPremium = PremiumCalculator.Calculate(BusinessType, newInsuredValue).AnnualPremium;
            var amount = Proration.Prorate(newPremium - PremiumInForce, Term.DaysRemainingFrom(effectiveDate), Term.Days);

            var versionNumber = CurrentVersion.VersionNumber + 1;
            _versions.Add(new PolicyVersion(versionNumber, VersionType.Endorsement, effectiveDate, newInsuredValue,
                newPremium, who, utcNow));

            var movement = new PremiumMovement(MovementType.Endorsement, effectiveDate, amount, versionNumber, who, utcNow, why);
            _movements.Add(movement);
            RowVersion++;
            return movement;
        }

        /// <summary>
        /// R04: cancels the policy from <paramref name="effectiveDate"/>; records the prorated refund of the
        /// premium in force (BR-PR3). The policy is Cancelled immediately (D11).
        /// </summary>
        public PremiumMovement Cancel(DateOnly effectiveDate, string reason, string agent, DateTime utcNow)
        {
            var who = Guard.Required(agent, "agent", 100);
            var why = Guard.Required(reason, "reason", 500);

            EnsureActive(utcNow);
            EnsureEffectiveDate(effectiveDate, utcNow);

            var amount = -Proration.Prorate(PremiumInForce, Term.DaysRemainingFrom(effectiveDate), Term.Days);

            Status = PolicyStatus.Cancelled;
            CancellationEffectiveDate = effectiveDate;

            var movement = new PremiumMovement(MovementType.Cancellation, effectiveDate, amount,
                CurrentVersion.VersionNumber, who, utcNow, why);
            _movements.Add(movement);
            RowVersion++;
            return movement;
        }

        private void EnsureActive(DateTime utcNow)
        {
            var status = GetStatus(utcNow);
            if (status != PolicyStatus.Active)
            {
                throw DomainErrors.PolicyNotActive(PolicyNumber, status.ToString());
            }
        }

        /// <summary>AC-03.3 – AC-03.5, also applied to cancellations (AC-04.3).</summary>
        private void EnsureEffectiveDate(DateOnly effectiveDate, DateTime utcNow)
        {
            var today = Today(utcNow);
            if (effectiveDate < today)
            {
                throw DomainErrors.EffectiveDateInPast(effectiveDate, today);
            }

            if (!Term.Contains(effectiveDate))
            {
                throw DomainErrors.EffectiveDateOutsideTerm(effectiveDate, StartDate, EndDate);
            }

            var lastChange = CurrentVersion.EffectiveDate;
            if (effectiveDate < lastChange)
            {
                throw DomainErrors.EffectiveDateBeforeLastChange(effectiveDate, lastChange);
            }
        }
    }
}
