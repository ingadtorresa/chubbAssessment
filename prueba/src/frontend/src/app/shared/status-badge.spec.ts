import { TestBed } from '@angular/core/testing';
import { StatusBadge } from './status-badge';

describe('StatusBadge (AC-05.6)', () => {
  async function render(kind: 'quote' | 'policy', status: string): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('kind', kind);
    fixture.componentRef.setInput('status', status);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('shows a readable label, a colour and a tooltip that explains the status', async () => {
    const element = await render('quote', 'PendingReview');
    const badge = element.querySelector('.badge')!;

    expect(badge.textContent).toContain('Pending review');
    expect(badge.classList).toContain('badge-warning');
    expect(element.querySelector('[role="tooltip"]')?.textContent).toContain('Another agent must approve it');
  });

  it('explains that a cancelled policy can no longer change', async () => {
    const element = await render('policy', 'Cancelled');

    expect(element.querySelector('.badge')?.classList).toContain('badge-danger');
    expect(element.querySelector('[role="tooltip"]')?.textContent).toContain('No further changes');
  });

  it('is reachable with the keyboard', async () => {
    const element = await render('policy', 'Active');

    expect(element.querySelector('.badge')?.getAttribute('tabindex')).toBe('0');
    expect(element.querySelector('[role="tooltip"]')?.textContent).toContain('will be in force from its start date');
  });
});
