import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { NorthgateApi } from '../../core/api/northgate-api';
import { BusinessType, Catalogs, ReviewRule } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { FieldError } from '../../shared/field-error';
import { BUSINESS_TYPE_LABELS, businessTypeLabel } from '../../shared/labels';

const FIELDS = ['maxInsuredValueWithoutReview', 'highRiskMaxInsuredValueWithoutReview', 'highRiskBusinessTypes', 'reason'] as const;

/**
 * R07: the review rule in force, its history (append-only, D6) and a form that creates a new version.
 * New versions apply to new quotes only; existing quotes keep the version they were evaluated with.
 */
@Component({
  selector: 'app-review-rule-page',
  imports: [ReactiveFormsModule, CurrencyPipe, DatePipe, FieldError, ErrorBanner],
  templateUrl: './review-rule-page.html',
})
export class ReviewRulePage {
  private readonly api = inject(NorthgateApi);

  protected readonly versions = signal<ReviewRule[]>([]);
  protected readonly catalogs = signal<Catalogs | null>(null);
  protected readonly loading = signal(true);
  protected readonly loadError = signal<ApiError | null>(null);
  protected readonly error = signal<ApiError | null>(null);
  protected readonly busy = signal(false);
  protected readonly notice = signal<string | null>(null);
  protected readonly showForm = signal(false);
  protected readonly businessTypes = Object.keys(BUSINESS_TYPE_LABELS) as BusinessType[];
  protected readonly businessTypeLabel = businessTypeLabel;
  protected submitted = false;

  /** E13 returns the versions newest first. */
  protected readonly current = computed(() => this.versions()[0] ?? null);
  protected readonly extraErrors = computed(() => {
    const error = this.error();
    return error ? unmatchedFieldErrors(error, FIELDS) : [];
  });

  protected readonly form = new FormGroup({
    maxInsuredValueWithoutReview: new FormControl<number | null>(null, Validators.required),
    highRiskMaxInsuredValueWithoutReview: new FormControl<number | null>(null, Validators.required),
    highRiskBusinessTypes: new FormGroup(
      Object.fromEntries(
        (Object.keys(BUSINESS_TYPE_LABELS) as BusinessType[]).map((t) => [t, new FormControl(false, { nonNullable: true })]),
      ) as Record<BusinessType, FormControl<boolean>>,
    ),
    reason: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(500)] }),
  });

  constructor() {
    this.load();
  }

  protected openForm(): void {
    const current = this.current();
    if (current) {
      this.form.reset({
        maxInsuredValueWithoutReview: current.maxInsuredValueWithoutReview,
        highRiskMaxInsuredValueWithoutReview: current.highRiskMaxInsuredValueWithoutReview,
        highRiskBusinessTypes: Object.fromEntries(
          this.businessTypes.map((t) => [t, current.highRiskBusinessTypes.includes(t)]),
        ) as Record<BusinessType, boolean>,
        reason: '',
      });
    }
    const limits = this.catalogs()?.limits;
    if (limits) {
      for (const control of [this.form.controls.maxInsuredValueWithoutReview, this.form.controls.highRiskMaxInsuredValueWithoutReview]) {
        control.setValidators([Validators.required, Validators.min(limits.minInsuredValue), Validators.max(limits.maxInsuredValue)]);
        control.updateValueAndValidity();
      }
    }
    this.submitted = false;
    this.error.set(null);
    this.notice.set(null);
    this.showForm.set(true);
  }

  protected submit(): void {
    this.submitted = true;
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) return;

    const value = this.form.getRawValue();
    this.busy.set(true);
    this.error.set(null);
    this.api
      .changeReviewRule({
        maxInsuredValueWithoutReview: value.maxInsuredValueWithoutReview!,
        highRiskMaxInsuredValueWithoutReview: value.highRiskMaxInsuredValueWithoutReview!,
        highRiskBusinessTypes: this.businessTypes.filter((t) => value.highRiskBusinessTypes[t]),
        reason: value.reason.trim(),
      })
      .subscribe({
        next: (rule) => {
          this.busy.set(false);
          this.showForm.set(false);
          this.versions.update((versions) => [rule, ...versions]);
          this.notice.set(`Version ${rule.version} is now in force for new quotes.`);
        },
        error: (error: unknown) => {
          this.busy.set(false);
          this.error.set(toApiError(error));
        },
      });
  }

  private load(): void {
    forkJoin({ versions: this.api.getReviewRuleVersions(), catalogs: this.api.getCatalogs() }).subscribe({
      next: ({ versions, catalogs }) => {
        this.versions.set(versions);
        this.catalogs.set(catalogs);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.loadError.set(toApiError(error));
        this.loading.set(false);
      },
    });
  }
}
