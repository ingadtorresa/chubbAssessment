using System.Globalization;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Entity.Rules;

namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>A priced offer (R01). It becomes at most one policy (R02).</summary>
    public class Quote
    {
        public const int ValidityDays = 30;
        public const int MaxStartDateDaysAhead = 60;

        private Quote()
        {
        }

        public int Id { get; private set; }

        public string QuoteNumber { get; private set; } = string.Empty;

        public string BusinessName { get; private set; } = string.Empty;

        public BusinessType BusinessType { get; private set; }

        public decimal InsuredValue { get; private set; }

        public string Jurisdiction { get; private set; } = string.Empty;

        public string TimeZone { get; private set; } = string.Empty;

        public DateOnly StartDate { get; private set; }

        public DateOnly EndDate { get; private set; }

        public decimal AnnualPremium { get; private set; }

        public decimal RatePerThousand { get; private set; }

        public bool LargeValueLoadingApplied { get; private set; }

        public bool MinimumPremiumApplied { get; private set; }

        /// <summary>Creation date in the jurisdiction's time zone.</summary>
        public DateOnly CreatedOn { get; private set; }

        /// <summary><c>CreatedOn.AddDays(30)</c>, inclusive.</summary>
        public DateOnly ValidUntil { get; private set; }

        /// <summary>00:00 local time of the day after <see cref="ValidUntil"/>, in UTC (lets the database filter by status).</summary>
        public DateTime ExpiresAtUtc { get; private set; }

        public string CreatedBy { get; private set; } = string.Empty;

        public DateTime CreatedAtUtc { get; private set; }

        public bool RequiresReview { get; private set; }

        public List<string> ReviewReasons { get; private set; } = new();

        /// <summary>Version of the review rule the quote was evaluated with (A9).</summary>
        public int ReviewRuleVersion { get; private set; }

        public ReviewDecision? ReviewDecision { get; private set; }

        public string? ReviewedBy { get; private set; }

        public DateTime? ReviewedAtUtc { get; private set; }

        public string? ReviewComment { get; private set; }

        public string? PolicyNumber { get; private set; }

        /// <summary>Optimistic concurrency token, incremented on every change.</summary>
        public int RowVersion { get; private set; }

        /// <summary>R01: validates the request, prices it (BR-P) and evaluates the review rule (BR-R).</summary>
        public static Quote Create(
            string quoteNumber,
            string businessName,
            BusinessType businessType,
            decimal insuredValue,
            DateOnly startDate,
            Jurisdiction jurisdiction,
            string createdBy,
            DateTime createdAtUtc,
            ReviewRuleVersion reviewRule)
        {
            var name = Guard.Required(businessName, "businessName", 200, minLength: 2);
            if (!Enum.IsDefined(businessType))
            {
                throw DomainErrors.Validation("businessType", "Business type must be Office, RetailShop, Restaurant or Workshop.");
            }

            var today = BusinessCalendar.Today(createdAtUtc, jurisdiction.TimeZone);
            var latestStart = today.AddDays(MaxStartDateDaysAhead);
            if (startDate < today || startDate > latestStart)
            {
                throw DomainErrors.Validation("startDate",
                    $"Start date must be between {Iso(today)} and {Iso(latestStart)}.");
            }

            var premium = PremiumCalculator.Calculate(businessType, insuredValue);
            var term = PolicyTerm.FromStartDate(startDate);
            var reasons = reviewRule.Evaluate(businessType, insuredValue);

            return new Quote
            {
                QuoteNumber = quoteNumber,
                BusinessName = name,
                BusinessType = businessType,
                InsuredValue = insuredValue,
                Jurisdiction = jurisdiction.Code,
                TimeZone = jurisdiction.TimeZone,
                StartDate = term.StartDate,
                EndDate = term.EndDate,
                AnnualPremium = premium.AnnualPremium,
                RatePerThousand = premium.RatePerThousand,
                LargeValueLoadingApplied = premium.LargeValueLoadingApplied,
                MinimumPremiumApplied = premium.MinimumPremiumApplied,
                CreatedOn = today,
                ValidUntil = today.AddDays(ValidityDays),
                ExpiresAtUtc = BusinessCalendar.StartOfDayUtc(today.AddDays(ValidityDays + 1), jurisdiction.TimeZone),
                CreatedBy = Guard.Required(createdBy, "createdBy", 100),
                CreatedAtUtc = createdAtUtc,
                RequiresReview = reasons.Count > 0,
                ReviewReasons = reasons.ToList(),
                ReviewRuleVersion = reviewRule.Version
            };
        }

        /// <summary>
        /// Assigns the quote number after the request has been validated, so invalid requests do not consume
        /// numbers of the sequence.
        /// </summary>
        public void AssignNumber(string quoteNumber)
        {
            if (!string.IsNullOrEmpty(QuoteNumber))
            {
                throw new InvalidOperationException($"Quote {QuoteNumber} already has a number.");
            }

            QuoteNumber = quoteNumber;
        }

        public DateOnly Today(DateTime utcNow) => BusinessCalendar.Today(utcNow, TimeZone);

        /// <summary>Derived status, evaluated in the order of requirements.md §2.</summary>
        public QuoteStatus GetStatus(DateTime utcNow)
        {
            if (PolicyNumber is not null) return QuoteStatus.Issued;
            if (ReviewDecision == Enums.ReviewDecision.Rejected) return QuoteStatus.Rejected;
            if (Today(utcNow) > ValidUntil) return QuoteStatus.Expired;
            if (RequiresReview && ReviewDecision is null) return QuoteStatus.PendingReview;
            return QuoteStatus.ReadyToIssue;
        }

        public void Approve(string reviewer, string comment, DateTime utcNow) =>
            Decide(Enums.ReviewDecision.Approved, reviewer, comment, utcNow);

        public void Reject(string reviewer, string comment, DateTime utcNow) =>
            Decide(Enums.ReviewDecision.Rejected, reviewer, comment, utcNow);

        /// <summary>R02 preconditions (AC-02.3 – AC-02.6).</summary>
        public void EnsureCanBeIssued(DateTime utcNow)
        {
            if (PolicyNumber is not null) throw DomainErrors.QuoteAlreadyIssued(QuoteNumber, PolicyNumber);
            if (ReviewDecision == Enums.ReviewDecision.Rejected) throw DomainErrors.QuoteRejected(QuoteNumber);

            var today = Today(utcNow);
            if (today > ValidUntil) throw DomainErrors.QuoteExpired(QuoteNumber, ValidUntil);
            if (RequiresReview && ReviewDecision is null) throw DomainErrors.QuoteReviewPending(QuoteNumber);
            if (StartDate < today) throw DomainErrors.QuoteStartDateInPast(QuoteNumber, StartDate);
        }

        internal void MarkIssued(string policyNumber)
        {
            PolicyNumber = policyNumber;
            RowVersion++;
        }

        private void Decide(ReviewDecision decision, string reviewer, string comment, DateTime utcNow)
        {
            var who = Guard.Required(reviewer, "reviewer", 100);
            var why = Guard.Required(comment, "comment", 500);

            if (PolicyNumber is not null) throw DomainErrors.QuoteAlreadyIssued(QuoteNumber, PolicyNumber);
            if (!RequiresReview) throw DomainErrors.QuoteReviewNotRequired(QuoteNumber);
            if (ReviewDecision is not null) throw DomainErrors.QuoteAlreadyReviewed(QuoteNumber, ReviewDecision.Value.ToString());
            if (Today(utcNow) > ValidUntil) throw DomainErrors.QuoteExpired(QuoteNumber, ValidUntil);
            if (Guard.SameAgent(who, CreatedBy)) throw DomainErrors.ReviewerMustDifferFromCreator(QuoteNumber);

            ReviewDecision = decision;
            ReviewedBy = who;
            ReviewedAtUtc = utcNow;
            ReviewComment = why;
            RowVersion++;
        }

        private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
