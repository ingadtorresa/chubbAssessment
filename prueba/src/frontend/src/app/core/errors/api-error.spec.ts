import { HttpErrorResponse } from '@angular/common/http';
import { toApiError, unmatchedFieldErrors } from './api-error';

const traceId = '00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01';

function httpError(status: number, error: unknown): HttpErrorResponse {
  return new HttpErrorResponse({ status, error });
}

describe('toApiError (AC-N2.4)', () => {
  it('maps a business error code to the dictionary message and keeps the API detail', () => {
    const error = toApiError(
      httpError(422, {
        code: 'QUOTE_EXPIRED',
        title: 'The quote has expired.',
        detail: 'Quote Q-000001 was valid until 2027-01-04.',
        traceId,
      }),
    );

    expect(error.code).toBe('QUOTE_EXPIRED');
    expect(error.message).toBe('The quote has expired. Create a new quote.');
    expect(error.detail).toBe('Quote Q-000001 was valid until 2027-01-04.');
    expect(error.message).not.toContain('422');
  });

  it('keeps the field errors of a validation failure', () => {
    const error = toApiError(
      httpError(400, {
        code: 'VALIDATION_FAILED',
        title: 'One or more validation errors occurred.',
        errors: { insuredValue: ['Insured value must be between 10,000.00 and 2,000,000.00.'] },
        traceId,
      }),
    );

    expect(error.fieldErrors['insuredValue']).toEqual(['Insured value must be between 10,000.00 and 2,000,000.00.']);
    expect(error.message).toBe('Some fields are not valid. Check the messages under each field.');
  });

  it('falls back to the API title for a code that is not in the dictionary', () => {
    const error = toApiError(httpError(422, { code: 'SOMETHING_NEW', title: 'Something new happened.', traceId }));

    expect(error.message).toBe('Something new happened.');
  });

  it('shows the traceId for an unexpected error, never internal details', () => {
    const error = toApiError(
      httpError(500, { code: 'INTERNAL_ERROR', title: 'An unexpected error occurred.', detail: 'stack…', traceId }),
    );

    expect(error.code).toBe('INTERNAL_ERROR');
    expect(error.message).toBe(`Unexpected error. Reference: ${traceId}`);
    expect(error.detail).toBeNull();
  });

  it('treats a response without a code as unexpected', () => {
    expect(toApiError(httpError(502, '<html>Bad gateway</html>')).message).toBe('Unexpected error.');
  });

  it('reports a network failure without an HTTP status', () => {
    const error = toApiError(httpError(0, new ProgressEvent('error')));

    expect(error.code).toBe('NETWORK_ERROR');
    expect(error.message).toContain('cannot be reached');
  });

  it('parses a problem sent as a string', () => {
    const error = toApiError(httpError(404, JSON.stringify({ code: 'POLICY_NOT_FOUND', title: 'x', traceId })));

    expect(error.message).toBe('This policy does not exist. Check the policy number.');
  });

  it('lists field errors that the form does not show', () => {
    const error = toApiError(
      httpError(400, { code: 'VALIDATION_FAILED', errors: { reason: ['Reason is required.'], body: ['Bad body.'] } }),
    );

    expect(unmatchedFieldErrors(error, ['reason'])).toEqual(['Bad body.']);
  });
});
