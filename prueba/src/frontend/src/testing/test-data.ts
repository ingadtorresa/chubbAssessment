import { Catalogs, PolicyDetail, Quote } from '../app/core/api/models';

export const API = 'http://localhost:5101/api';
export const TRACE_ID = '00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01';

export function aQuote(overrides: Partial<Quote> = {}): Quote {
  return {
    quoteNumber: 'Q-000001',
    businessName: 'La Bella Restaurant',
    businessType: 'Restaurant',
    insuredValue: 600000,
    jurisdiction: 'ES',
    timeZone: 'Europe/Madrid',
    startDate: '2026-12-15',
    endDate: '2027-12-14',
    annualPremium: 2244,
    rating: { ratePerThousand: 3.4, largeValueLoadingApplied: true, minimumPremiumApplied: false },
    createdOn: '2026-12-05',
    validUntil: '2027-01-04',
    createdBy: 'maria.lopez',
    createdAtUtc: '2026-12-05T09:15:00Z',
    status: 'PendingReview',
    requiresReview: true,
    reviewReasons: ['Restaurant with insured value above 500,000.00'],
    reviewRuleVersion: 1,
    review: null,
    policyNumber: null,
    ...overrides,
  };
}

export function aPolicy(overrides: Partial<PolicyDetail> = {}): PolicyDetail {
  return {
    policyNumber: 'NGC-2026-000001',
    quoteNumber: 'Q-000001',
    businessName: 'La Bella Restaurant',
    businessType: 'Restaurant',
    jurisdiction: 'ES',
    timeZone: 'Europe/Madrid',
    startDate: '2026-12-15',
    endDate: '2027-12-14',
    termDays: 365,
    status: 'Active',
    cancellationEffectiveDate: null,
    currentInsuredValue: 600000,
    premiumInForce: 2244,
    netPremium: 2244,
    issuedBy: 'maria.lopez',
    issuedAtUtc: '2026-12-05T10:05:00Z',
    versions: [
      {
        versionNumber: 1,
        type: 'Issue',
        effectiveDate: '2026-12-15',
        insuredValue: 600000,
        annualPremium: 2244,
        recordedBy: 'maria.lopez',
        recordedAtUtc: '2026-12-05T10:05:00Z',
      },
    ],
    movements: [
      {
        type: 'Issue',
        effectiveDate: '2026-12-15',
        amount: 2244,
        policyVersion: 1,
        recordedBy: 'maria.lopez',
        recordedAtUtc: '2026-12-05T10:05:00Z',
        reason: 'Issued from quote Q-000001',
      },
    ],
    ...overrides,
  };
}

export function someCatalogs(): Catalogs {
  return {
    businessTypes: [
      { code: 'Office', name: 'Office', ratePerThousand: 1.2 },
      { code: 'RetailShop', name: 'Retail shop', ratePerThousand: 2.1 },
      { code: 'Restaurant', name: 'Restaurant', ratePerThousand: 3.4 },
      { code: 'Workshop', name: 'Workshop', ratePerThousand: 4.5 },
    ],
    jurisdictions: [
      { code: 'ES', name: 'Spain', timeZone: 'Europe/Madrid', today: '2026-12-05' },
      { code: 'CO', name: 'Colombia', timeZone: 'America/Bogota', today: '2026-12-04' },
    ],
    limits: {
      minInsuredValue: 10000,
      maxInsuredValue: 2000000,
      maxStartDateDaysAhead: 60,
      quoteValidityDays: 30,
      minimumAnnualPremium: 150,
      largeValueThreshold: 500000,
      largeValueLoadingPercent: 10,
    },
  };
}

export function problem(code: string, extra: Record<string, unknown> = {}) {
  return { type: `https://northgate.example/errors/${code}`, title: code, code, traceId: TRACE_ID, ...extra };
}
