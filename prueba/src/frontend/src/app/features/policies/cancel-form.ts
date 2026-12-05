import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NorthgateApi } from '../../core/api/northgate-api';
import { PolicyDetail } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { FieldError } from '../../shared/field-error';
import { earliestEffectiveDate } from './effective-date';

const FIELDS = ['effectiveDate', 'reason'] as const;

/**
 * R04: cancel from an effective date; the API records the prorated refund. Cancelling cannot be undone,
 * so the agent confirms in a second step.
 */
@Component({
  selector: 'app-cancel-form',
  imports: [ReactiveFormsModule, CurrencyPipe, FieldError, ErrorBanner],
  templateUrl: './cancel-form.html',
})
export class CancelForm {
  private readonly api = inject(NorthgateApi);

  readonly policy = input.required<PolicyDetail>();
  readonly today = input<string | null>(null);
  readonly policyCancelled = output<PolicyDetail>();
  readonly closed = output<void>();

  protected readonly form = new FormGroup({
    effectiveDate: new FormControl('', { nonNullable: true, validators: Validators.required }),
    reason: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(500)] }),
  });

  protected readonly busy = signal(false);
  protected readonly confirming = signal(false);
  protected readonly error = signal<ApiError | null>(null);
  protected submitted = false;

  protected readonly minDate = computed(() => earliestEffectiveDate(this.policy(), this.today()));
  protected readonly extraErrors = computed(() => {
    const error = this.error();
    return error ? unmatchedFieldErrors(error, FIELDS) : [];
  });

  protected submit(): void {
    this.submitted = true;
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) return;

    if (!this.confirming()) {
      this.confirming.set(true);
      return;
    }

    const value = this.form.getRawValue();
    this.busy.set(true);
    this.error.set(null);
    this.api
      .cancelPolicy(this.policy().policyNumber, { effectiveDate: value.effectiveDate, reason: value.reason.trim() })
      .subscribe({
        next: (policy) => {
          this.busy.set(false);
          this.policyCancelled.emit(policy);
        },
        error: (error: unknown) => {
          this.busy.set(false);
          this.confirming.set(false);
          this.error.set(toApiError(error));
        },
      });
  }
}
