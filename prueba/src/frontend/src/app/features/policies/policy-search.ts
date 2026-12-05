import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { catchError, map, of, switchMap, tap } from 'rxjs';
import { NorthgateApi } from '../../core/api/northgate-api';
import { PagedResult, POLICY_STATUSES, PolicyStatus, PolicySummary } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { businessTypeLabel } from '../../shared/labels';
import { Pager } from '../../shared/pager';
import { readSearchQuery } from '../../shared/search-query';
import { POLICY_STATUS_INFO, StatusBadge } from '../../shared/status-badge';

/** R06: search policies by number or business name (partial, case-insensitive) and filter by status. */
@Component({
  selector: 'app-policy-search',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, StatusBadge, ErrorBanner, Pager],
  templateUrl: './policy-search.html',
})
export class PolicySearch {
  private readonly api = inject(NorthgateApi);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly statuses = POLICY_STATUSES;
  protected readonly statusInfo = POLICY_STATUS_INFO;
  protected readonly businessTypeLabel = businessTypeLabel;
  protected readonly unmatchedFieldErrors = unmatchedFieldErrors;

  protected readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    status: new FormControl<PolicyStatus | ''>('', { nonNullable: true }),
  });

  protected readonly result = signal<PagedResult<PolicySummary> | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal<ApiError | null>(null);

  constructor() {
    this.route.queryParamMap
      .pipe(
        map((params) => readSearchQuery<PolicyStatus>(params)),
        tap((query) => {
          this.filters.setValue({ search: query.search, status: query.status }, { emitEvent: false });
          this.loading.set(true);
          this.error.set(null);
        }),
        switchMap((query) =>
          this.api.searchPolicies(query).pipe(
            catchError((error: unknown) => {
              this.error.set(toApiError(error));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((result) => {
        this.result.set(result);
        this.loading.set(false);
      });
  }

  protected search(): void {
    const { search, status } = this.filters.getRawValue();
    void this.router.navigate([], { queryParams: { search: search.trim() || null, status: status || null, page: null } });
  }

  protected goToPage(page: number): void {
    void this.router.navigate([], { queryParams: { page }, queryParamsHandling: 'merge' });
  }

  protected open(policyNumber: string): void {
    void this.router.navigate(['/policies', policyNumber]);
  }
}
