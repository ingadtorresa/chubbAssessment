import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import { ApiError } from '../core/errors/api-error';

export type ClientMessages = Partial<Record<string, string>>;

/**
 * Shows the messages for one field under it: client-side checks for immediate feedback (D13)
 * and the server's field errors from a VALIDATION_FAILED response (AC-N2.2, AC-N2.4).
 */
@Component({
  selector: 'app-field-error',
  template: `
    @for (message of messages(); track message) {
      <div class="field-error">{{ message }}</div>
    }
  `,
})
export class FieldError {
  readonly field = input.required<string>();
  readonly control = input<AbstractControl | null>(null);
  readonly apiError = input<ApiError | null>(null);
  readonly clientMessages = input<ClientMessages>({});
  /** When true, untouched fields also show their client-side messages. */
  readonly submitted = input(false);

  // A method, not a computed signal: reactive-form state is not a signal, so it is read on every check.
  protected messages(): string[] {
    const server = this.apiError()?.fieldErrors[this.field()] ?? [];
    return [...this.clientErrors(), ...server];
  }

  private clientErrors(): string[] {
    const control = this.control();
    if (!control?.errors || !(control.touched || this.submitted())) return [];
    return Object.keys(control.errors).map((key) => this.clientMessages()[key] ?? 'This value is not valid.');
  }
}
