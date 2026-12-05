import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { AgentStore } from './core/agent/agent-store';

describe('App shell', () => {
  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('asks for the agent name on the first visit', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('app-agent-prompt')).not.toBeNull();
    expect(element.textContent).toContain('Who is working?');
  });

  it('shows the agent in the header once the name is entered', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    const input = element.querySelector<HTMLInputElement>('#agentName')!;
    input.value = 'maria.lopez';
    input.dispatchEvent(new Event('input'));
    element.querySelector<HTMLButtonElement>('app-agent-prompt button[type="submit"]')!.click();
    await fixture.whenStable();

    expect(element.querySelector('app-agent-prompt')).toBeNull();
    expect(element.querySelector('.agent')?.textContent).toContain('maria.lopez');
    expect(TestBed.inject(AgentStore).agentName()).toBe('maria.lopez');
  });

  it('does not accept a blank agent name', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;

    element.querySelector<HTMLButtonElement>('app-agent-prompt button[type="submit"]')!.click();
    await fixture.whenStable();

    expect(element.querySelector('app-agent-prompt')).not.toBeNull();
    expect(element.querySelector('.field-error')?.textContent).toContain('Enter your agent name.');
  });
});
