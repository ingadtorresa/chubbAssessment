import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { API, aQuote, someCatalogs } from '../../../testing/test-data';
import { ReviewRule } from '../../core/api/models';
import { QuoteList } from './quote-list';
import { QuoteNew } from './quote-new';

const ruleV1: ReviewRule = {
  version: 1,
  maxInsuredValueWithoutReview: 1000000,
  highRiskBusinessTypes: ['Restaurant', 'Workshop'],
  highRiskMaxInsuredValueWithoutReview: 500000,
  description: 'Review is required when the insured value is above 1,000,000.00, or above 500,000.00 for Restaurant or Workshop.',
  createdBy: 'system',
  createdAtUtc: '2026-12-05T00:00:00Z',
  reason: 'Initial rule',
};

describe('Quotes screens (R01, R06, R07)', () => {
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('lists quotes pending review by default (the reviewers’ queue)', async () => {
    const fixture = TestBed.createComponent(QuoteList);
    await fixture.whenStable();

    const request = httpMock.expectOne((r) => r.url === `${API}/quotes`);
    expect(request.request.params.get('status')).toBe('PendingReview');
    expect(request.request.params.get('page')).toBe('1');
    expect(request.request.params.get('pageSize')).toBe('10');
    request.flush({ items: [aQuote()], page: 1, pageSize: 10, totalCount: 1, totalPages: 1 });
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).querySelector('tbody')?.textContent).toContain('Q-000001');
  });

  it('shows the review rule in force and limits the start date to the jurisdiction’s window', async () => {
    const fixture = TestBed.createComponent(QuoteNew);
    await fixture.whenStable();
    httpMock.expectOne(`${API}/catalogs`).flush(someCatalogs());
    httpMock.expectOne(`${API}/review-rule`).flush(ruleV1);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.textContent).toContain('Review rule (version 1)');

    const jurisdiction = element.querySelector<HTMLSelectElement>('#jurisdiction')!;
    jurisdiction.value = 'CO';
    jurisdiction.dispatchEvent(new Event('change'));
    await fixture.whenStable();

    const startDate = element.querySelector<HTMLInputElement>('#startDate')!;
    expect(startDate.min).toBe('2026-12-04');
    expect(startDate.max).toBe('2027-02-02');
  });

  it('sends the quote and opens it', async () => {
    const fixture = TestBed.createComponent(QuoteNew);
    await fixture.whenStable();
    httpMock.expectOne(`${API}/catalogs`).flush(someCatalogs());
    httpMock.expectOne(`${API}/review-rule`).flush(ruleV1);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    const set = (selector: string, value: string, event = 'input') => {
      const field = element.querySelector<HTMLInputElement | HTMLSelectElement>(selector)!;
      field.value = value;
      field.dispatchEvent(new Event(event));
    };
    set('#businessName', '  La Bella Restaurant ');
    set('#businessType', 'Restaurant', 'change');
    set('#jurisdiction', 'ES', 'change');
    set('#insuredValue', '600000');
    set('#startDate', '2026-12-15');
    element.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();

    const request = httpMock.expectOne(`${API}/quotes`);
    expect(request.request.body).toEqual({
      businessName: 'La Bella Restaurant',
      businessType: 'Restaurant',
      insuredValue: 600000,
      startDate: '2026-12-15',
      jurisdiction: 'ES',
    });
    request.flush(aQuote(), { status: 201, statusText: 'Created' });

    expect(navigate).toHaveBeenCalledWith(['/quotes', 'Q-000001'], { state: { notice: 'Quote created.' } });
  });

  it('does not send a quote with an insured value out of range', async () => {
    const fixture = TestBed.createComponent(QuoteNew);
    await fixture.whenStable();
    httpMock.expectOne(`${API}/catalogs`).flush(someCatalogs());
    httpMock.expectOne(`${API}/review-rule`).flush(ruleV1);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    const value = element.querySelector<HTMLInputElement>('#insuredValue')!;
    value.value = '5000';
    value.dispatchEvent(new Event('input'));
    element.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    await fixture.whenStable();

    httpMock.expectNone(`${API}/quotes`);
    expect(element.textContent).toContain('The insured value is below the minimum.');
  });
});
