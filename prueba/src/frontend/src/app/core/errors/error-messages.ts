/**
 * NFR2 / AC-N2.4: user-oriented text for every error code of the API contract (§5).
 * The API's `title` is the fallback for a code that is not listed here.
 */
export const ERROR_MESSAGES: Readonly<Record<string, string>> = {
  VALIDATION_FAILED: 'Some fields are not valid. Check the messages under each field.',
  AGENT_NAME_REQUIRED: 'Enter your agent name (top right) before making changes.',
  QUOTE_NOT_FOUND: 'This quote does not exist. Check the quote number.',
  POLICY_NOT_FOUND: 'This policy does not exist. Check the policy number.',
  QUOTE_ALREADY_ISSUED: 'This quote has already been issued as a policy.',
  QUOTE_ALREADY_REVIEWED: 'Another agent has already reviewed this quote.',
  POLICY_NOT_ACTIVE: 'The policy is no longer active, so it cannot be changed.',
  CONCURRENCY_CONFLICT: 'Someone else changed this record at the same time. Reload the page and try again.',
  QUOTE_EXPIRED: 'The quote has expired. Create a new quote.',
  QUOTE_START_DATE_IN_PAST: 'The start date of this quote has passed. Create a new quote with a current start date.',
  QUOTE_REVIEW_PENDING: 'This quote must be approved by another agent before it can be issued.',
  QUOTE_REJECTED: 'This quote was rejected in review and cannot be issued.',
  QUOTE_REVIEW_NOT_REQUIRED: 'This quote does not need a review.',
  REVIEWER_MUST_DIFFER_FROM_CREATOR: 'You created this quote. A different agent must review it.',
  EFFECTIVE_DATE_IN_PAST: 'The effective date cannot be in the past.',
  EFFECTIVE_DATE_OUTSIDE_TERM: 'The effective date must be within the policy term.',
  EFFECTIVE_DATE_BEFORE_LAST_CHANGE: 'The effective date cannot be earlier than the latest change to the policy.',
  INSURED_VALUE_UNCHANGED: 'The new insured value is the same as the current one.',
  ENDORSEMENT_REQUIRES_REVIEW:
    'This increase requires an underwriting review, which endorsements cannot get. Cancel the policy and create a new quote.',
  NOT_FOUND: 'The page or record you asked for does not exist.',
  METHOD_NOT_ALLOWED: 'This action is not available.',
  UNSUPPORTED_MEDIA_TYPE: 'The request could not be processed.',
};

export const NETWORK_ERROR_MESSAGE = 'The server cannot be reached. Check your connection or try again later.';

export function unexpectedErrorMessage(traceId: string | null): string {
  return traceId ? `Unexpected error. Reference: ${traceId}` : 'Unexpected error.';
}
