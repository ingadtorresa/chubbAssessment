import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable, catchError, of, switchMap, tap } from 'rxjs';
import { AgentStore } from '../../core/agent/agent-store';
import { NorthgateApi } from '../../core/api/northgate-api';
import { Catalogs, Quote } from '../../core/api/models';
import { ApiError, toApiError, unmatchedFieldErrors } from '../../core/errors/api-error';
import { ErrorBanner } from '../../shared/error-banner';
import { FieldError } from '../../shared/field-error';
import { businessTypeLabel } from '../../shared/labels';
import { readNavigationNotice } from '../../shared/navigation-notice';
import { StatusBadge } from '../../shared/status-badge';

/** Quote detail: premium breakdown, review (R07: approve / reject with four-eyes) and issue (R02). */
@Component({
  selector: 'app-quote-detail',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe, DatePipe, StatusBadge, ErrorBanner, FieldError],
  templateUrl: './quote-detail.html',
})
export class QuoteDetailPage {
  private readonly api = inject(NorthgateApi);
  private readonly router = inject(Router);
  private readonly agent = inject(AgentStore);

  /** Route parameter (withComponentInputBinding). */
  readonly quoteNumber = input.required<string>();

  protected readonly quote = signal<Quote | null>(null);
  protected readonly catalogs = signal<Catalogs | null>(null);
  protected readonly loading = signal(true);
  protected readonly loadError = signal<ApiError | null>(null);
  protected readonly actionError = signal<ApiError | null>(null);
  protected readonly busy = signal(false);
  protected readonly notice = signal<string | null>(readNavigationNotice());
  protected readonly businessTypeLabel = businessTypeLabel;
  protected submitted = false;

  protected readonly comment = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(500)],
  });

  /** Four-eyes (BR-R5): the creator cannot review. Shown in advance; the API enforces it. */
  protected readonly isCreator = computed(() => {
    const quote = this.quote();
    const agent = this.agent.agentName();
    return !!quote && !!agent && quote.createdBy.trim().toLowerCase() === agent.trim().toLowerCase();
  });

  /** Jurisdiction name and "today" there (D12), from the catalog, as on the policy page. */
  protected readonly jurisdiction = computed(() => {
    const quote = this.quote();
    return this.catalogs()?.jurisdictions.find((j) => j.code === quote?.jurisdiction) ?? null;
  });

  protected readonly extraErrors = computed(() => {
    const error = this.actionError();
    return error ? unmatchedFieldErrors(error, ['comment']) : [];
  });

  constructor() {
    this.api
      .getCatalogs()
      .pipe(takeUntilDestroyed())
      .subscribe({ next: (catalogs) => this.catalogs.set(catalogs), error: () => this.catalogs.set(null) });

    toObservable(this.quoteNumber)
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.loadError.set(null);
        }),
        switchMap((number) =>
          this.api.getQuote(number).pipe(
            catchError((error: unknown) => {
              this.loadError.set(toApiError(error));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((quote) => {
        this.quote.set(quote);
        this.loading.set(false);
      });
  }

  protected review(decision: 'approve' | 'reject'): void {
    const quote = this.quote();
    this.submitted = true;
    this.comment.markAsTouched();
    if (!quote || this.comment.invalid || this.busy()) return;

    const comment = this.comment.value.trim();
    const request =
      decision === 'approve'
        ? this.api.approveQuote(quote.quoteNumber, comment)
        : this.api.rejectQuote(quote.quoteNumber, comment);

    this.run(request, (updated) => {
      this.quote.set(updated);
      this.comment.reset();
      this.submitted = false;
      this.notice.set(decision === 'approve' ? 'Quote approved. It can now be issued.' : 'Quote rejected.');
    });
  }

  protected issue(): void {
    const quote = this.quote();
    if (!quote || this.busy()) return;
    this.run(this.api.issueQuote(quote.quoteNumber), (policy) => {
      void this.router.navigate(['/policies', policy.policyNumber], {
        state: { notice: `Policy ${policy.policyNumber} issued from quote ${quote.quoteNumber}.` },
      });
    });
  }

  private run<T>(request: Observable<T>, onSuccess: (value: T) => void): void {
    this.busy.set(true);
    this.actionError.set(null);
    this.notice.set(null);
    request.subscribe({
      next: (value) => {
        this.busy.set(false);
        onSuccess(value);
      },
      error: (error: unknown) => {
        this.busy.set(false);
        this.actionError.set(toApiError(error));
      },
    });
  }
}
