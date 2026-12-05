import { Component, input } from '@angular/core';
import { ApiError } from '../core/errors/api-error';

/** Visible message for a business or unexpected error (AC-N2.4). Field errors are shown by app-field-error. */
@Component({
  selector: 'app-error-banner',
  template: `
    @if (error(); as e) {
      <div class="alert alert-error" role="alert">
        <strong>{{ e.message }}</strong>
        @if (e.detail) {
          <div class="detail">{{ e.detail }}</div>
        }
        @for (message of extraMessages(); track message) {
          <div class="detail">{{ message }}</div>
        }
      </div>
    }
  `,
  styles: `
    .detail { margin-top: 0.25rem; }
  `,
})
export class ErrorBanner {
  readonly error = input<ApiError | null>(null);
  /** Field errors that have no field on screen. */
  readonly extraMessages = input<string[]>([]);
}
