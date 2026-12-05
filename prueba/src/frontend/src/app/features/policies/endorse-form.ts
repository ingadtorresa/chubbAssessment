import { CurrencyPipe } from '@angular/common';
import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NorthgateApi } from '../../core/api/northgate-api';
import { Limits, PolicyDetail } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { FieldError } from '../../shared/field-error';
import { earliestEffectiveDate } from './effective-date';

const FIELDS = ['newInsuredValue', 'effectiveDate', 'reason'] as const;

/** R03: change the insured value from an effective date; the API records the version and the prorated movement. */
@Component({
  selector: 'app-endorse-form',
  imports: [ReactiveFormsModule, CurrencyPipe, FieldError, ErrorBanner],
  templateUrl: './endorse-form.html',
})
export class EndorseForm {
  private readonly api = inject(NorthgateApi);

  readonly policy = input.required<PolicyDetail>();
  readonly today = input<string | null>(null);
  readonly limits = input<Limits | null>(null);
  readonly endorsed = output<PolicyDetail>();
  readonly closed = output<void>();

  protected readonly form = new FormGroup({
    newInsuredValue: new FormControl<number | null>(null, Validators.required),
    effectiveDate: new FormControl('', { nonNullable: true, validators: Validators.required }),
    reason: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(500)] }),
  });

  protected readonly busy = signal(false);
  protected readonly error = signal<ApiError | null>(null);
  protected submitted = false;

  protected readonly minDate = computed(() => earliestEffectiveDate(this.policy(), this.today()));
  protected readonly extraErrors = computed(() => {
    const error = this.error();
    return error ? unmatchedFieldErrors(error, FIELDS) : [];
  });

  constructor() {
    // Client-side range check for immediate feedback; the API validates again.
    effect(() => {
      const limits = this.limits();
      const control = this.form.controls.newInsuredValue;
      control.setValidators(
        limits
          ? [Validators.required, Validators.min(limits.minInsuredValue), Validators.max(limits.maxInsuredValue)]
          : [Validators.required],
      );
      control.updateValueAndValidity();
    });
  }

  protected submit(): void {
    this.submitted = true;
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) return;

    const value = this.form.getRawValue();
    this.busy.set(true);
    this.error.set(null);
    this.api
      .endorsePolicy(this.policy().policyNumber, {
        newInsuredValue: value.newInsuredValue!,
        effectiveDate: value.effectiveDate,
        reason: value.reason.trim(),
      })
      .subscribe({
        next: (policy) => {
          this.busy.set(false);
          this.endorsed.emit(policy);
        },
        error: (error: unknown) => {
          this.busy.set(false);
          this.error.set(toApiError(error));
        },
      });
  }
}
