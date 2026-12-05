import { convertToParamMap } from '@angular/router';
import { PolicyDetail } from '../core/api/models';
import { earliestEffectiveDate } from '../features/policies/effective-date';
import { addDays } from './dates';
import { readSearchQuery } from './search-query';

describe('addDays', () => {
  it('adds days to a business date without time-zone shifts', () => {
    expect(addDays('2026-12-05', 60)).toBe('2027-02-03');
    expect(addDays('2028-02-28', 1)).toBe('2028-02-29');
  });
});

describe('readSearchQuery', () => {
  it('uses page 1, page size 10 and the default status when the URL has no filters', () => {
    const query = readSearchQuery(convertToParamMap({}), 'PendingReview');

    expect(query).toEqual({ search: '', status: 'PendingReview', page: 1, pageSize: 10 });
  });

  it('treats an empty status as "all statuses"', () => {
    expect(readSearchQuery(convertToParamMap({ status: '' }), 'PendingReview').status).toBe('');
  });

  it('ignores an invalid page number', () => {
    expect(readSearchQuery(convertToParamMap({ page: 'abc' })).page).toBe(1);
    expect(readSearchQuery(convertToParamMap({ page: '-2' })).page).toBe(1);
    expect(readSearchQuery(convertToParamMap({ page: '3' })).page).toBe(3);
  });
});

describe('earliestEffectiveDate', () => {
  const policy = {
    startDate: '2026-12-15',
    endDate: '2027-12-14',
    versions: [
      { versionNumber: 1, effectiveDate: '2026-12-15' },
      { versionNumber: 2, effectiveDate: '2027-06-01' },
    ],
  } as PolicyDetail;

  it('is not before the latest change', () => {
    expect(earliestEffectiveDate(policy, '2027-05-20')).toBe('2027-06-01');
  });

  it('is not before today in the jurisdiction', () => {
    expect(earliestEffectiveDate(policy, '2027-07-10')).toBe('2027-07-10');
  });

  it('falls back to the latest change when today is unknown', () => {
    expect(earliestEffectiveDate(policy, null)).toBe('2027-06-01');
  });
});
