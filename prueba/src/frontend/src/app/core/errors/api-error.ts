import { HttpErrorResponse } from '@angular/common/http';
import { ERROR_MESSAGES, NETWORK_ERROR_MESSAGE, unexpectedErrorMessage } from './error-messages';

/** An API error ready to show: the agent never sees HTTP status numbers (AC-N2.4). */
export interface ApiError {
  /** Stable code from the API (e.g. QUOTE_EXPIRED), or NETWORK_ERROR / INTERNAL_ERROR. */
  code: string;
  /** User-oriented message from the dictionary (fallback: the API title). */
  message: string;
  /** Specific detail from the API (e.g. dates involved), if any. */
  detail: string | null;
  /** Field errors keyed by camelCase field name (AC-N2.2). */
  fieldErrors: Record<string, string[]>;
  traceId: string | null;
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export function toApiError(error: unknown): ApiError {
  if (!(error instanceof HttpErrorResponse)) {
    return unexpected(null);
  }

  if (error.status === 0) {
    return { code: 'NETWORK_ERROR', message: NETWORK_ERROR_MESSAGE, detail: null, fieldErrors: {}, traceId: null };
  }

  const problem = asProblem(error.error);
  const traceId = problem?.traceId ?? null;

  if (!problem?.code || error.status >= 500) {
    return unexpected(traceId);
  }

  return {
    code: problem.code,
    message: ERROR_MESSAGES[problem.code] ?? problem.title ?? unexpectedErrorMessage(traceId),
    detail: problem.detail ?? null,
    fieldErrors: problem.errors ?? {},
    traceId,
  };
}

/** Field errors for fields that the form does not show, so they are not lost. */
export function unmatchedFieldErrors(error: ApiError, formFields: readonly string[]): string[] {
  return Object.entries(error.fieldErrors)
    .filter(([field]) => !formFields.includes(field))
    .flatMap(([, messages]) => messages);
}

function unexpected(traceId: string | null): ApiError {
  return {
    code: 'INTERNAL_ERROR',
    message: unexpectedErrorMessage(traceId),
    detail: null,
    fieldErrors: {},
    traceId,
  };
}

function asProblem(body: unknown): ProblemDetails | null {
  if (body && typeof body === 'object') return body as ProblemDetails;
  if (typeof body === 'string') {
    try {
      return JSON.parse(body) as ProblemDetails;
    } catch {
      return null;
    }
  }
  return null;
}
