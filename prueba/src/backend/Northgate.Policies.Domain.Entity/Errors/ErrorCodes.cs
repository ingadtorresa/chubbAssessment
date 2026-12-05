namespace Northgate.Policies.Domain.Entity.Errors
{
    /// <summary>Error catalog (api-contract.md §5).</summary>
    public static class ErrorCodes
    {
        public const string ValidationFailed = "VALIDATION_FAILED";
        public const string AgentNameRequired = "AGENT_NAME_REQUIRED";
        public const string QuoteNotFound = "QUOTE_NOT_FOUND";
        public const string PolicyNotFound = "POLICY_NOT_FOUND";
        public const string QuoteAlreadyIssued = "QUOTE_ALREADY_ISSUED";
        public const string QuoteAlreadyReviewed = "QUOTE_ALREADY_REVIEWED";
        public const string PolicyNotActive = "POLICY_NOT_ACTIVE";
        public const string ConcurrencyConflict = "CONCURRENCY_CONFLICT";
        public const string QuoteExpired = "QUOTE_EXPIRED";
        public const string QuoteStartDateInPast = "QUOTE_START_DATE_IN_PAST";
        public const string QuoteReviewPending = "QUOTE_REVIEW_PENDING";
        public const string QuoteRejected = "QUOTE_REJECTED";
        public const string QuoteReviewNotRequired = "QUOTE_REVIEW_NOT_REQUIRED";
        public const string ReviewerMustDifferFromCreator = "REVIEWER_MUST_DIFFER_FROM_CREATOR";
        public const string EffectiveDateInPast = "EFFECTIVE_DATE_IN_PAST";
        public const string EffectiveDateOutsideTerm = "EFFECTIVE_DATE_OUTSIDE_TERM";
        public const string EffectiveDateBeforeLastChange = "EFFECTIVE_DATE_BEFORE_LAST_CHANGE";
        public const string InsuredValueUnchanged = "INSURED_VALUE_UNCHANGED";
        public const string EndorsementRequiresReview = "ENDORSEMENT_REQUIRES_REVIEW";
        public const string InternalError = "INTERNAL_ERROR";
    }
}
