import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-base-url';
import {
  CancelPolicyRequest,
  Catalogs,
  ChangeReviewRuleRequest,
  CreateQuoteRequest,
  EndorsePolicyRequest,
  PagedResult,
  PolicyDetail,
  PolicyStatus,
  PolicySummary,
  Quote,
  QuoteStatus,
  QuoteSummary,
  ReviewRule,
  SearchQuery,
} from './models';

/** One method per endpoint of the API contract (E1–E14). No business rules here: the backend owns them (D13). */
@Injectable({ providedIn: 'root' })
export class NorthgateApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  // E1
  getCatalogs(): Observable<Catalogs> {
    return this.http.get<Catalogs>(`${this.baseUrl}/catalogs`);
  }

  // E2
  createQuote(request: CreateQuoteRequest): Observable<Quote> {
    return this.http.post<Quote>(`${this.baseUrl}/quotes`, request);
  }

  // E3
  searchQuotes(query: SearchQuery<QuoteStatus>): Observable<PagedResult<QuoteSummary>> {
    return this.http.get<PagedResult<QuoteSummary>>(`${this.baseUrl}/quotes`, { params: toParams(query) });
  }

  // E4
  getQuote(quoteNumber: string): Observable<Quote> {
    return this.http.get<Quote>(`${this.baseUrl}/quotes/${encodeURIComponent(quoteNumber)}`);
  }

  // E5
  approveQuote(quoteNumber: string, comment: string): Observable<Quote> {
    return this.http.post<Quote>(`${this.baseUrl}/quotes/${encodeURIComponent(quoteNumber)}/approve`, { comment });
  }

  // E6
  rejectQuote(quoteNumber: string, comment: string): Observable<Quote> {
    return this.http.post<Quote>(`${this.baseUrl}/quotes/${encodeURIComponent(quoteNumber)}/reject`, { comment });
  }

  // E7
  issueQuote(quoteNumber: string): Observable<PolicyDetail> {
    return this.http.post<PolicyDetail>(`${this.baseUrl}/quotes/${encodeURIComponent(quoteNumber)}/issue`, null);
  }

  // E8
  searchPolicies(query: SearchQuery<PolicyStatus>): Observable<PagedResult<PolicySummary>> {
    return this.http.get<PagedResult<PolicySummary>>(`${this.baseUrl}/policies`, { params: toParams(query) });
  }

  // E9
  getPolicy(policyNumber: string): Observable<PolicyDetail> {
    return this.http.get<PolicyDetail>(`${this.baseUrl}/policies/${encodeURIComponent(policyNumber)}`);
  }

  // E10
  endorsePolicy(policyNumber: string, request: EndorsePolicyRequest): Observable<PolicyDetail> {
    return this.http.post<PolicyDetail>(
      `${this.baseUrl}/policies/${encodeURIComponent(policyNumber)}/endorsements`,
      request,
    );
  }

  // E11
  cancelPolicy(policyNumber: string, request: CancelPolicyRequest): Observable<PolicyDetail> {
    return this.http.post<PolicyDetail>(
      `${this.baseUrl}/policies/${encodeURIComponent(policyNumber)}/cancellation`,
      request,
    );
  }

  // E12
  getReviewRule(): Observable<ReviewRule> {
    return this.http.get<ReviewRule>(`${this.baseUrl}/review-rule`);
  }

  // E13
  getReviewRuleVersions(): Observable<ReviewRule[]> {
    return this.http.get<ReviewRule[]>(`${this.baseUrl}/review-rule/versions`);
  }

  // E14
  changeReviewRule(request: ChangeReviewRuleRequest): Observable<ReviewRule> {
    return this.http.put<ReviewRule>(`${this.baseUrl}/review-rule`, request);
  }
}

function toParams<T extends string>(query: SearchQuery<T>): HttpParams {
  let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
  const search = query.search?.trim();
  if (search) params = params.set('search', search);
  if (query.status) params = params.set('status', query.status);
  return params;
}
