import { Component, inject, output } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { FieldError } from '../../shared/field-error';
import { AGENT_NAME_MAX_LENGTH, AgentStore } from './agent-store';

/**
 * Asks for the agent's name on the first visit (and when the agent changes it from the header).
 * Every change is recorded with this name (NFR1: who).
 */
@Component({
  selector: 'app-agent-prompt',
  imports: [ReactiveFormsModule, FieldError],
  template: `
    <div class="modal-backdrop">
      <form class="modal" [formGroup]="form" (ngSubmit)="save()" aria-labelledby="agent-prompt-title">
        <h2 id="agent-prompt-title">Who is working?</h2>
        <p>Enter your agent name. It is recorded with every quote, review, policy, endorsement and cancellation.</p>
        <label for="agentName">Agent name</label>
        <input id="agentName" formControlName="name" autocomplete="username" [attr.maxlength]="maxLength" autofocus />
        <app-field-error
          field="agentName"
          [control]="name"
          [submitted]="submitted"
          [clientMessages]="{ required: 'Enter your agent name.', maxlength: 'Use at most 100 characters.' }"
        />
        <div class="actions">
          @if (store.hasAgent()) {
            <button type="button" class="btn btn-secondary" (click)="closed.emit()">Cancel</button>
          }
          <button type="submit" class="btn btn-primary">Continue</button>
        </div>
      </form>
    </div>
  `,
})
export class AgentPrompt {
  protected readonly store = inject(AgentStore);
  protected readonly maxLength = AGENT_NAME_MAX_LENGTH;
  protected submitted = false;
  protected readonly name = new FormControl(this.store.agentName() ?? '', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(AGENT_NAME_MAX_LENGTH), blankValidator],
  });
  // The FormGroup directive is what emits ngSubmit (and prevents the native form submission).
  protected readonly form = new FormGroup({ name: this.name });

  readonly closed = output<void>();

  protected save(): void {
    this.submitted = true;
    if (this.name.invalid) return;
    this.store.setAgentName(this.name.value);
    this.closed.emit();
  }
}

function blankValidator(control: AbstractControl<string>): ValidationErrors | null {
  return control.value && !control.value.trim() ? { required: true } : null;
}
