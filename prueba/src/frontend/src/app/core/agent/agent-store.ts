import { Injectable, computed, signal } from '@angular/core';

export const AGENT_NAME_HEADER = 'X-Agent-Name';
export const AGENT_NAME_MAX_LENGTH = 100;
const STORAGE_KEY = 'northgate.agentName';

/**
 * Identity of the agent using the browser (A7: no authentication in scope).
 * The name is kept in localStorage and sent in the X-Agent-Name header on every change (NFR1).
 */
@Injectable({ providedIn: 'root' })
export class AgentStore {
  private readonly name = signal<string | null>(readStored());

  readonly agentName = this.name.asReadonly();
  readonly hasAgent = computed(() => !!this.name());

  setAgentName(value: string): void {
    const trimmed = value.trim();
    if (!trimmed || trimmed.length > AGENT_NAME_MAX_LENGTH) {
      throw new Error(`The agent name must have between 1 and ${AGENT_NAME_MAX_LENGTH} characters.`);
    }
    localStorage.setItem(STORAGE_KEY, trimmed);
    this.name.set(trimmed);
  }

  clear(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.name.set(null);
  }
}

function readStored(): string | null {
  const value = localStorage.getItem(STORAGE_KEY)?.trim();
  return value ? value : null;
}
