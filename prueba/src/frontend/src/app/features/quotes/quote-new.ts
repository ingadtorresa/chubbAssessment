import { CurrencyPipe, PercentPipe } from '@angular/common';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { NorthgateApi } from '../../core/api/northgate-api';
import { BusinessType, Catalogs, ReviewRule } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { addDays } from '../../shared/dates';
import { ErrorBanner } from '../../shared/error-banner';
import { FieldError } from '../../shared/field-error';

const FIELDS = ['businessName', 'businessType', 'insuredValue', 'startDate', 'jurisdiction'] as const;

/**
 * R01: quote form. Shows the rates, limits and review rule in force (R07) so the agent knows the outcome
 * in advance; the premium itself is only calculated by the API (D13).
 */
@Component({
  selector: 'app-quote-new',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, PercentPipe, FieldError, ErrorBanner],
  templateUrl: './quote-new.html',
  styles: `
    .layout { display: grid; grid-template-columns: 3fr 2fr; gap: 1rem; align-items: start; }
    @media (max-width: 800px) { .layout { grid-template-columns: 1fr; } }
    aside h2 { margin-top: 0; }
    ul { padding-left: 1.2rem; margin: 0; }
  `,
})
export class QuoteNew {
  private readonly api = inject(NorthgateApi);
  private readonly router = inject(Router);

  protected readonly catalogs = signal<Catalogs | null>(null);
  protected readonly reviewRule = signal<ReviewRule | null>(null);
  protected readonly loadError = signal<ApiError | null>(null);
  protected readonly busy = signal(false);
  protected readonly error = signal<ApiError | null>(null);
  protected submitted = false;

  protected readonly form = new FormGroup({
    businessName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(200)],
    }),
    businessType: new FormControl<BusinessType | ''>('', { nonNullable: true, validators: Validators.required }),
    insuredValue: new FormControl<number | null>(null, Validators.required),
    startDate: new FormControl('', { nonNullable: true, validators: Validators.required }),
    jurisdiction: new FormControl('', { nonNullable: true, validators: Validators.required }),
  });

  private readonly jurisdictionCode = toSignal(this.form.controls.jurisdiction.valueChanges, { initialValue: '' });

  /** Start-date window (BR-T1): from today to today + 60 days, in the selected jurisdiction. */
  protected readonly startDateRange = computed(() => {
    const catalogs = this.catalogs();
    const jurisdiction = catalogs?.jurisdictions.find((j) => j.code === this.jurisdictionCode());
    if (!catalogs || !jurisdiction) return null;
    return { min: jurisdiction.today, max: addDays(jurisdiction.today, catalogs.limits.maxStartDateDaysAhead) };
  });

  protected readonly extraErrors = computed(() => {
    const error = this.error();
    return error ? unmatchedFieldErrors(error, FIELDS) : [];
  });

  constructor() {
    forkJoin({ catalogs: this.api.getCatalogs(), rule: this.api.getReviewRule() })
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: ({ catalogs, rule }) => {
          this.catalogs.set(catalogs);
          this.reviewRule.set(rule);
        },
        error: (error: unknown) => this.loadError.set(toApiError(error)),
      });

    effect(() => {
      const limits = this.catalogs()?.limits;
      if (!limits) return;
      const control = this.form.controls.insuredValue;
      control.setValidators([
        Validators.required,
        Validators.min(limits.minInsuredValue),
        Validators.max(limits.maxInsuredValue),
      ]);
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
      .createQuote({
        businessName: value.businessName.trim(),
        businessType: value.businessType as BusinessType,
        insuredValue: value.insuredValue!,
        startDate: value.startDate,
        jurisdiction: value.jurisdiction,
      })
      .subscribe({
        next: (quote) => {
          this.busy.set(false);
          void this.router.navigate(['/quotes', quote.quoteNumber], { state: { notice: 'Quote created.' } });
        },
        error: (error: unknown) => {
          this.busy.set(false);
          this.error.set(toApiError(error));
        },
      });
  }
}
