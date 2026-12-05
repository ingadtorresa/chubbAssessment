import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AgentPrompt } from './core/agent/agent-prompt';
import { AgentStore } from './core/agent/agent-store';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, AgentPrompt],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly agent = inject(AgentStore);
  private readonly changingAgent = signal(false);

  /** Shown on the first visit (no stored name) and when the agent asks to change the name. */
  protected readonly showAgentPrompt = computed(() => !this.agent.hasAgent() || this.changingAgent());

  protected changeAgent(): void {
    this.changingAgent.set(true);
  }

  protected agentPromptClosed(): void {
    this.changingAgent.set(false);
  }
}
