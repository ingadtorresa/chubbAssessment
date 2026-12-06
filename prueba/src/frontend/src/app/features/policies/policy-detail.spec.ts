import { formatDate } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API, aPolicy, problem, someCatalogs } from '../../../testing/test-data';
import { agentHeaderInterceptor } from '../../core/agent/agent-header.interceptor';
import { AgentStore } from '../../core/agent/agent-store';
import { PolicyDetail } from '../../core/api/models';
import { PolicyDetailPage } from './policy-detail';

describe('PolicyDetailPage (R03, R04, R05)', () => {
  let fixture: ComponentFixture<PolicyDetailPage>;
  let httpMock: HttpTestingController;

  async function open(policy: PolicyDetail): Promise<HTMLElement> {
    fixture = TestBed.createComponent(PolicyDetailPage);
    fixture.componentRef.setInput('policyNumber', policy.policyNumber);
    await fixture.whenStable();
    httpMock.expectOne(`${API}/catalogs`).flush(someCatalogs());
    httpMock.expectOne(`${API}/policies/${policy.policyNumber}`).flush(policy);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function button(element: HTMLElement, text: string): HTMLButtonElement | undefined {
    return [...element.querySelectorAll('button')].find((b) => b.textContent?.trim() === text);
  }

  function type(element: HTMLElement, selector: string, value: string): void {
    const input = element.querySelector<HTMLInputElement | HTMLTextAreaElement>(selector)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([agentHeaderInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    httpMock = TestBed.inject(HttpTestingController);
    TestBed.inject(AgentStore).setAgentName('maria.lopez');
  });

  afterEach(() => httpMock.verify());

  it('shows who, when and why for every premium movement (NFR1)', async () => {
    const element = await open(aPolicy());
    const row = element.querySelectorAll('table')[0].querySelector('tbody tr')!;

    expect(row.textContent).toContain('maria.lopez');
    // A5: recording instants are shown in the agent's local time.
    expect(row.textContent).toContain(formatDate('2026-12-05T10:05:00Z', 'yyyy-MM-dd HH:mm', 'en-US'));
    expect(row.textContent).toContain('Issued from quote Q-000001');
  });

  it('shows the jurisdiction, its time zone and today in that jurisdiction', async () => {
    const element = await open(aPolicy());

    expect(element.textContent).toContain('Spain (ES)');
    expect(element.textContent).toContain('Europe/Madrid');
    expect(element.textContent).toContain('today is 2026-12-05');
  });

  it('offers Endorse and Cancel only for an Active policy (AC-05.6)', async () => {
    const element = await open(aPolicy({ status: 'Cancelled', cancellationEffectiveDate: '2027-09-01' }));

    expect(button(element, 'Endorse insured value')).toBeUndefined();
    expect(button(element, 'Cancel policy')).toBeUndefined();
    expect(element.textContent).toContain('Cancelled from');
  });

  it('records an endorsement and shows the premium movement', async () => {
    const element = await open(aPolicy());
    button(element, 'Endorse insured value')!.click();
    await fixture.whenStable();

    type(element, '#newInsuredValue', '700000');
    type(element, '#endorseEffectiveDate', '2027-06-01');
    type(element, '#endorseReason', 'Second dining room');
    button(element, 'Record endorsement')!.click();

    const request = httpMock.expectOne(`${API}/policies/NGC-2026-000001/endorsements`);
    expect(request.request.body).toEqual({
      newInsuredValue: 700000,
      effectiveDate: '2027-06-01',
      reason: 'Second dining room',
    });
    const endorsed = aPolicy();
    endorsed.movements.push({
      type: 'Endorsement',
      effectiveDate: '2027-06-01',
      amount: 201.86,
      policyVersion: 2,
      recordedBy: 'maria.lopez',
      recordedAtUtc: '2027-05-20T08:00:00Z',
      reason: 'Second dining room',
    });
    request.flush(endorsed, { status: 201, statusText: 'Created' });
    await fixture.whenStable();

    expect(element.querySelector('[role="status"]')?.textContent).toContain('Premium movement: €201.86');
  });

  it('shows the server field error under its field', async () => {
    const element = await open(aPolicy());
    button(element, 'Endorse insured value')!.click();
    await fixture.whenStable();

    type(element, '#newInsuredValue', '700000');
    type(element, '#endorseEffectiveDate', '2027-06-01');
    type(element, '#endorseReason', 'Second dining room');
    button(element, 'Record endorsement')!.click();
    httpMock.expectOne(`${API}/policies/NGC-2026-000001/endorsements`).flush(
      problem('VALIDATION_FAILED', { errors: { newInsuredValue: ['Insured value must have at most two decimals.'] } }),
      { status: 400, statusText: 'Bad Request' },
    );
    await fixture.whenStable();

    const field = element.querySelector('#newInsuredValue')!.closest('.form-field')!;
    expect(field.querySelector('.field-error')?.textContent).toContain('at most two decimals');
  });

  it('asks for confirmation before cancelling', async () => {
    const element = await open(aPolicy());
    button(element, 'Cancel policy')!.click();
    await fixture.whenStable();

    type(element, '#cancelEffectiveDate', '2027-09-01');
    type(element, '#cancelReason', 'Business closed');
    const submit = element.querySelector<HTMLButtonElement>('app-cancel-form button[type="submit"]')!;
    submit.click();
    await fixture.whenStable();

    httpMock.expectNone(`${API}/policies/NGC-2026-000001/cancellation`);
    expect(element.textContent).toContain('This cannot be undone.');

    submit.click();
    const request = httpMock.expectOne(`${API}/policies/NGC-2026-000001/cancellation`);
    expect(request.request.body).toEqual({ effectiveDate: '2027-09-01', reason: 'Business closed' });
    request.flush(aPolicy({ status: 'Cancelled', cancellationEffectiveDate: '2027-09-01' }), {
      status: 201,
      statusText: 'Created',
    });
    await fixture.whenStable();

    expect(button(element, 'Endorse insured value')).toBeUndefined();
  });
});
