// Types that mirror the API contract (prueba/especificacion/api-contract.md).
// Business dates travel as "yyyy-MM-dd" strings; instants as ISO 8601 UTC strings.

export type BusinessType = 'Office' | 'RetailShop' | 'Restaurant' | 'Workshop';
export type QuoteStatus = 'PendingReview' | 'ReadyToIssue' | 'Issued' | 'Rejected' | 'Expired';
export type PolicyStatus = 'Active' | 'Cancelled' | 'Expired';
export type ReviewDecision = 'Approved' | 'Rejected';
export type VersionType = 'Issue' | 'Endorsement';
export type MovementType = 'Issue' | 'Endorsement' | 'Cancellation';

export const QUOTE_STATUSES: QuoteStatus[] = ['PendingReview', 'ReadyToIssue', 'Issued', 'Rejected', 'Expired'];
export const POLICY_STATUSES: PolicyStatus[] = ['Active', 'Cancelled', 'Expired'];

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface BusinessTypeInfo {
  code: BusinessType;
  name: string;
  ratePerThousand: number;
}

export interface Jurisdiction {
  code: string;
  name: string;
  timeZone: string;
  today: string;
}

export interface Limits {
  minInsuredValue: number;
  maxInsuredValue: number;
  maxStartDateDaysAhead: number;
  quoteValidityDays: number;
  minimumAnnualPremium: number;
  largeValueThreshold: number;
  largeValueLoadingPercent: number;
}

export interface Catalogs {
  businessTypes: BusinessTypeInfo[];
  jurisdictions: Jurisdiction[];
  limits: Limits;
}

export interface Rating {
  ratePerThousand: number;
  largeValueLoadingApplied: boolean;
  minimumPremiumApplied: boolean;
}

export interface Review {
  decision: ReviewDecision;
  decidedBy: string;
  decidedAtUtc: string;
  comment: string;
}

export interface Quote {
  quoteNumber: string;
  businessName: string;
  businessType: BusinessType;
  insuredValue: number;
  jurisdiction: string;
  timeZone: string;
  startDate: string;
  endDate: string;
  annualPremium: number;
  rating: Rating;
  createdOn: string;
  validUntil: string;
  createdBy: string;
  createdAtUtc: string;
  status: QuoteStatus;
  requiresReview: boolean;
  reviewReasons: string[];
  reviewRuleVersion: number;
  review: Review | null;
  policyNumber: string | null;
}

export interface QuoteSummary {
  quoteNumber: string;
  businessName: string;
  businessType: BusinessType;
  insuredValue: number;
  annualPremium: number;
  jurisdiction: string;
  startDate: string;
  validUntil: string;
  status: QuoteStatus;
  createdBy: string;
}

export interface PolicyVersion {
  versionNumber: number;
  type: VersionType;
  effectiveDate: string;
  insuredValue: number;
  annualPremium: number;
  recordedBy: string;
  recordedAtUtc: string;
}

export interface PremiumMovement {
  type: MovementType;
  effectiveDate: string;
  amount: number;
  policyVersion: number;
  recordedBy: string;
  recordedAtUtc: string;
  reason: string;
}

export interface PolicyDetail {
  policyNumber: string;
  quoteNumber: string;
  businessName: string;
  businessType: BusinessType;
  jurisdiction: string;
  timeZone: string;
  startDate: string;
  endDate: string;
  termDays: number;
  status: PolicyStatus;
  cancellationEffectiveDate: string | null;
  currentInsuredValue: number;
  premiumInForce: number;
  netPremium: number;
  issuedBy: string;
  issuedAtUtc: string;
  versions: PolicyVersion[];
  movements: PremiumMovement[];
}

export interface PolicySummary {
  policyNumber: string;
  businessName: string;
  businessType: BusinessType;
  jurisdiction: string;
  status: PolicyStatus;
  startDate: string;
  endDate: string;
  currentInsuredValue: number;
  premiumInForce: number;
}

export interface ReviewRule {
  version: number;
  maxInsuredValueWithoutReview: number;
  highRiskBusinessTypes: BusinessType[];
  highRiskMaxInsuredValueWithoutReview: number;
  description: string;
  createdBy: string;
  createdAtUtc: string;
  reason: string;
}

// Requests

export interface CreateQuoteRequest {
  businessName: string;
  businessType: BusinessType;
  insuredValue: number;
  startDate: string;
  jurisdiction: string;
}

export interface EndorsePolicyRequest {
  newInsuredValue: number;
  effectiveDate: string;
  reason: string;
}

export interface CancelPolicyRequest {
  effectiveDate: string;
  reason: string;
}

export interface ChangeReviewRuleRequest {
  maxInsuredValueWithoutReview: number;
  highRiskBusinessTypes: BusinessType[];
  highRiskMaxInsuredValueWithoutReview: number;
  reason: string;
}

export interface SearchQuery<TStatus extends string> {
  search?: string;
  status?: TStatus | '';
  page: number;
  pageSize: number;
}
