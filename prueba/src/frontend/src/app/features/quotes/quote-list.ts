import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { catchError, map, of, switchMap, tap } from 'rxjs';
import { NorthgateApi } from '../../core/api/northgate-api';
import { PagedResult, QUOTE_STATUSES, QuoteStatus, QuoteSummary } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { businessTypeLabel } from '../../shared/labels';
import { Pager } from '../../shared/pager';
import { readSearchQuery } from '../../shared/search-query';
import { QUOTE_STATUS_INFO, StatusBadge } from '../../shared/status-badge';

/** Quote list for R06 / R07. The default filter is "Pending review", the reviewers' work queue. */
@Component({
  selector: 'app-quote-list',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, StatusBadge, ErrorBanner, Pager],
  templateUrl: './quote-list.html',
})
export class QuoteList {
  static readonly defaultStatus: QuoteStatus = 'PendingReview';

  private readonly api = inject(NorthgateApi);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly statuses = QUOTE_STATUSES;
  protected readonly statusInfo = QUOTE_STATUS_INFO;
  protected readonly businessTypeLabel = businessTypeLabel;
  protected readonly unmatchedFieldErrors = unmatchedFieldErrors;

  protected readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    status: new FormControl<QuoteStatus | ''>(QuoteList.defaultStatus, { nonNullable: true }),
  });

  protected readonly result = signal<PagedResult<QuoteSummary> | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal<ApiError | null>(null);

  constructor() {
    this.route.queryParamMap
      .pipe(
        map((params) => readSearchQuery<QuoteStatus>(params, QuoteList.defaultStatus)),
        tap((query) => {
          this.filters.setValue({ search: query.search, status: query.status }, { emitEvent: false });
          this.loading.set(true);
          this.error.set(null);
        }),
        switchMap((query) =>
          this.api.searchQuotes(query).pipe(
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
    // status is always sent: an empty value means "all statuses" instead of the default filter.
    void this.router.navigate([], { queryParams: { search: search.trim() || null, status, page: null } });
  }

  protected goToPage(page: number): void {
    void this.router.navigate([], { queryParams: { page }, queryParamsHandling: 'merge' });
  }

  protected open(quoteNumber: string): void {
    void this.router.navigate(['/quotes', quoteNumber]);
  }
}
