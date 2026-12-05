import { PolicyDetail } from '../../core/api/models';

/**
 * Earliest effective date the API will accept for an endorsement or cancellation (AC-03.3 – AC-03.5):
 * not before today in the jurisdiction, the start of the term, or the latest version's effective date.
 * Only used as a hint and a date-picker limit; the API is the one that enforces it (D13).
 * "yyyy-MM-dd" strings compare correctly as text.
 */
export function earliestEffectiveDate(policy: PolicyDetail, today: string | null): string {
  const latestChange = policy.versions.reduce(
    (latest, v) => (v.effectiveDate > latest ? v.effectiveDate : latest),
    policy.startDate,
  );
  return [latestChange, today ?? ''].reduce((a, b) => (b > a ? b : a));
}
