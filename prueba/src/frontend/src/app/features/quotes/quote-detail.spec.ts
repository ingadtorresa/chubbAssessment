import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { API, aPolicy, aQuote, problem, someCatalogs } from '../../../testing/test-data';
import { agentHeaderInterceptor } from '../../core/agent/agent-header.interceptor';
import { AgentStore } from '../../core/agent/agent-store';
import { Quote } from '../../core/api/models';
import { QuoteDetailPage } from './quote-detail';

describe('QuoteDetailPage (R02, R07)', () => {
  let fixture: ComponentFixture<QuoteDetailPage>;
  let httpMock: HttpTestingController;

  async function open(quote: Quote, agent: string): Promise<HTMLElement> {
    TestBed.inject(AgentStore).setAgentName(agent);
    fixture = TestBed.createComponent(QuoteDetailPage);
    fixture.componentRef.setInput('quoteNumber', quote.quoteNumber);
    await fixture.whenStable();
    httpMock.expectOne(`${API}/catalogs`).flush(someCatalogs());
    httpMock.expectOne(`${API}/quotes/${quote.quoteNumber}`).flush(quote);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function button(element: HTMLElement, text: string): HTMLButtonElement {
    const found = [...element.querySelectorAll('button')].find((b) => b.textContent?.trim() === text);
    if (!found) throw new Error(`Button "${text}" not found`);
    return found;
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
  });

  afterEach(() => httpMock.verify());

  it('shows why the quote requires review and disables Issue while it is pending', async () => {
    const element = await open(aQuote(), 'juan.perez');

    expect(element.textContent).toContain('Restaurant with insured value above 500,000.00');
    expect(button(element, 'Issue policy').disabled).toBe(true);
  });

  it('shows the jurisdiction by name, its time zone and today there', async () => {
    const element = await open(aQuote(), 'juan.perez');

    expect(element.textContent).toContain('Spain (ES)');
    expect(element.textContent).toContain('Today is 2026-12-05 in Europe/Madrid.');
  });

  it('does not offer the review to the agent who created the quote (four-eyes)', async () => {
    const element = await open(aQuote({ createdBy: 'Maria.Lopez' }), 'maria.lopez');

    expect(element.textContent).toContain('A different agent must review it');
    expect(element.querySelector('#comment')).toBeNull();
  });

  it('requires a comment before approving', async () => {
    const element = await open(aQuote(), 'juan.perez');

    button(element, 'Approve').click();
    await fixture.whenStable();

    expect(element.textContent).toContain('Enter a comment for the decision.');
    httpMock.expectNone(`${API}/quotes/Q-000001/approve`);
  });

  it('approves with the comment and the reviewer name, then shows the decision', async () => {
    const element = await open(aQuote(), 'juan.perez');
    const comment = element.querySelector<HTMLTextAreaElement>('#comment')!;
    comment.value = 'Premises inspected.';
    comment.dispatchEvent(new Event('input'));

    button(element, 'Approve').click();
    const request = httpMock.expectOne(`${API}/quotes/Q-000001/approve`);
    expect(request.request.body).toEqual({ comment: 'Premises inspected.' });
    expect(request.request.headers.get('X-Agent-Name')).toBe('juan.perez');
    request.flush(
      aQuote({
        status: 'ReadyToIssue',
        review: {
          decision: 'Approved',
          decidedBy: 'juan.perez',
          decidedAtUtc: '2026-12-05T10:02:00Z',
          comment: 'Premises inspected.',
        },
      }),
    );
    await fixture.whenStable();

    expect(element.textContent).toContain('Quote approved. It can now be issued.');
    expect(element.textContent).toContain('Approved by juan.perez');
    expect(button(element, 'Issue policy').disabled).toBe(false);
  });

  it('shows a business error as a user message, without the HTTP status', async () => {
    const element = await open(aQuote({ status: 'ReadyToIssue', requiresReview: false, reviewReasons: [] }), 'juan.perez');

    button(element, 'Issue policy').click();
    httpMock
      .expectOne(`${API}/quotes/Q-000001/issue`)
      .flush(problem('QUOTE_EXPIRED', { detail: 'Quote Q-000001 was valid until 2027-01-04.' }), {
        status: 422,
        statusText: 'Unprocessable Entity',
      });
    await fixture.whenStable();

    const alert = element.querySelector('[role="alert"]')!;
    expect(alert.textContent).toContain('The quote has expired. Create a new quote.');
    expect(alert.textContent).toContain('valid until 2027-01-04');
    expect(alert.textContent).not.toContain('422');
  });

  it('opens the new policy after issuing', async () => {
    const element = await open(aQuote({ status: 'ReadyToIssue', requiresReview: false, reviewReasons: [] }), 'juan.perez');
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    button(element, 'Issue policy').click();
    httpMock.expectOne(`${API}/quotes/Q-000001/issue`).flush(aPolicy(), { status: 201, statusText: 'Created' });

    expect(navigate).toHaveBeenCalledWith(['/policies', 'NGC-2026-000001'], expect.anything());
  });
});
