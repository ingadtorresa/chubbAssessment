using System.Globalization;

namespace Northgate.Policies.Domain.Entity.Errors
{
    /// <summary>Factory of every domain error, so that titles and codes stay consistent.</summary>
    public static class DomainErrors
    {
        private static string D(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static DomainException Validation(string field, string message) =>
            new(DomainErrorKind.Validation, ErrorCodes.ValidationFailed, "One or more validation errors occurred.", message, field);

        public static DomainException AgentNameRequired() =>
            new(DomainErrorKind.Validation, ErrorCodes.AgentNameRequired, "The agent name is required.",
                "Send the agent name in the X-Agent-Name header (1-100 characters).");

        public static DomainException QuoteNotFound(string quoteNumber) =>
            new(DomainErrorKind.NotFound, ErrorCodes.QuoteNotFound, "The quote does not exist.", $"Quote {quoteNumber} was not found.");

        public static DomainException PolicyNotFound(string policyNumber) =>
            new(DomainErrorKind.NotFound, ErrorCodes.PolicyNotFound, "The policy does not exist.", $"Policy {policyNumber} was not found.");

        public static DomainException QuoteAlreadyIssued(string quoteNumber, string policyNumber) =>
            new(DomainErrorKind.Conflict, ErrorCodes.QuoteAlreadyIssued, "The quote has already been issued.", $"Quote {quoteNumber} was already issued as policy {policyNumber}.");

        public static DomainException QuoteAlreadyReviewed(string quoteNumber, string decision) =>
            new(DomainErrorKind.Conflict, ErrorCodes.QuoteAlreadyReviewed, "The quote has already been reviewed.", $"Quote {quoteNumber} was already {decision.ToLowerInvariant()}.");

        public static DomainException PolicyNotActive(string policyNumber, string status) =>
            new(DomainErrorKind.Conflict, ErrorCodes.PolicyNotActive, "The policy is not active.", $"Policy {policyNumber} is {status.ToLowerInvariant()}.");

        public static DomainException ConcurrencyConflict() =>
            new(DomainErrorKind.Conflict, ErrorCodes.ConcurrencyConflict, "The record was changed by someone else.", "Another change was saved first. Reload and try again.");

        public static DomainException QuoteExpired(string quoteNumber, DateOnly validUntil) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.QuoteExpired, "The quote has expired.", $"Quote {quoteNumber} was valid until {D(validUntil)}.");

        public static DomainException QuoteStartDateInPast(string quoteNumber, DateOnly startDate) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.QuoteStartDateInPast, "The quote's start date has passed.", $"Quote {quoteNumber} starts on {D(startDate)}, which is before today. Create a new quote.");

        public static DomainException QuoteReviewPending(string quoteNumber) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.QuoteReviewPending, "The quote is pending review.", $"Quote {quoteNumber} must be approved before it can be issued.");

        public static DomainException QuoteRejected(string quoteNumber) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.QuoteRejected, "The quote was rejected.", $"Quote {quoteNumber} was rejected in review and cannot be issued.");

        public static DomainException QuoteReviewNotRequired(string quoteNumber) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.QuoteReviewNotRequired, "The quote does not require review.", $"Quote {quoteNumber} does not require review.");

        public static DomainException ReviewerMustDifferFromCreator(string quoteNumber) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.ReviewerMustDifferFromCreator, "The reviewer must be a different agent.", $"Quote {quoteNumber} was created by the same agent; another agent must review it.");

        public static DomainException EffectiveDateInPast(DateOnly effectiveDate, DateOnly today) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.EffectiveDateInPast, "The effective date is in the past.", $"Effective date {D(effectiveDate)} is before today ({D(today)}).");

        public static DomainException EffectiveDateOutsideTerm(DateOnly effectiveDate, DateOnly start, DateOnly end) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.EffectiveDateOutsideTerm, "The effective date is outside the policy term.", $"Effective date {D(effectiveDate)} is outside the term {D(start)} to {D(end)}.");

        public static DomainException EffectiveDateBeforeLastChange(DateOnly effectiveDate, DateOnly lastChange) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.EffectiveDateBeforeLastChange, "The effective date is before the last change.", $"Effective date {D(effectiveDate)} is before the latest change effective on {D(lastChange)}.");

        public static DomainException InsuredValueUnchanged() =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.InsuredValueUnchanged, "The insured value is unchanged.", "The new insured value is equal to the current one.");

        public static DomainException EndorsementRequiresReview(IEnumerable<string> reasons) =>
            new(DomainErrorKind.BusinessRule, ErrorCodes.EndorsementRequiresReview, "The endorsement requires review.",
                $"The new insured value requires review ({string.Join("; ", reasons)}). Cancel the policy and create a new quote.");
    }
}
