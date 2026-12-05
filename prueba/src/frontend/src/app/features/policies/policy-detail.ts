import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, of, switchMap, tap } from 'rxjs';
import { NorthgateApi } from '../../core/api/northgate-api';
import { Catalogs, PolicyDetail, PremiumMovement } from '../../core/api/models';
import { ApiError, toApiError } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { businessTypeLabel } from '../../shared/labels';
import { readNavigationNotice } from '../../shared/navigation-notice';
import { StatusBadge } from '../../shared/status-badge';
import { CancelForm } from './cancel-form';
import { EndorseForm } from './endorse-form';

/** R05: policy data, versions and premium movements (who / when / why); R03 and R04 forms when Active. */
@Component({
  selector: 'app-policy-detail',
  imports: [RouterLink, CurrencyPipe, DatePipe, StatusBadge, ErrorBanner, EndorseForm, CancelForm],
  templateUrl: './policy-detail.html',
})
export class PolicyDetailPage {
  private readonly api = inject(NorthgateApi);

  /** Route parameter (withComponentInputBinding). */
  readonly policyNumber = input.required<string>();

  protected readonly policy = signal<PolicyDetail | null>(null);
  protected readonly catalogs = signal<Catalogs | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<ApiError | null>(null);
  protected readonly lastChange = signal<string | null>(readNavigationNotice());
  protected readonly activeForm = signal<'endorse' | 'cancel' | null>(null);
  protected readonly businessTypeLabel = businessTypeLabel;

  /** "Today" in the policy's jurisdiction (D12), from the catalog. */
  protected readonly today = computed(() => {
    const policy = this.policy();
    return this.catalogs()?.jurisdictions.find((j) => j.code === policy?.jurisdiction)?.today ?? null;
  });

  protected readonly jurisdictionName = computed(() => {
    const policy = this.policy();
    return this.catalogs()?.jurisdictions.find((j) => j.code === policy?.jurisdiction)?.name ?? policy?.jurisdiction;
  });

  /** Movements newest first, so the latest change is at the top. */
  protected readonly movements = computed(() => [...(this.policy()?.movements ?? [])].reverse());
  protected readonly versions = computed(() => [...(this.policy()?.versions ?? [])].reverse());

  constructor() {
    this.api
      .getCatalogs()
      .pipe(takeUntilDestroyed())
      .subscribe({ next: (catalogs) => this.catalogs.set(catalogs), error: () => this.catalogs.set(null) });

    toObservable(this.policyNumber)
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.error.set(null);
          this.activeForm.set(null);
        }),
        switchMap((number) =>
          this.api.getPolicy(number).pipe(
            catchError((error: unknown) => {
              this.error.set(toApiError(error));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((policy) => {
        this.policy.set(policy);
        this.loading.set(false);
      });
  }

  protected changed(policy: PolicyDetail, action: string): void {
    const movement: PremiumMovement | undefined = policy.movements.at(-1);
    this.policy.set(policy);
    this.activeForm.set(null);
    this.lastChange.set(movement ? `${action} recorded. Premium movement: ${formatEur(movement.amount)}.` : `${action} recorded.`);
  }

  protected toggle(form: 'endorse' | 'cancel'): void {
    this.lastChange.set(null);
    this.activeForm.update((current) => (current === form ? null : form));
  }
}

function formatEur(amount: number): string {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'EUR' }).format(amount);
}
