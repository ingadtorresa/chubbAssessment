# API contract (frontend ↔ backend)

## 1. Conventions

| Topic | Convention |
|---|---|
| Base path | `/api` |
| Format | JSON, camelCase properties, enums as strings |
| Business dates | `"yyyy-MM-dd"` (no time) |
| Instants | ISO 8601 UTC, e.g. `"2026-12-05T14:32:10Z"` |
| Amounts | JSON numbers with two decimals, EUR |
| Identifiers in routes | Human-readable numbers: `Q-000001`, `NGC-2026-000001` |
| Agent identity | Header `X-Agent-Name` (1–100 characters, trimmed) **required on every POST and PUT** |
| Errors | `application/problem+json` (§4) |
| Documentation | Swagger UI at `/swagger` (Development) |

Enumerations:

| Enum | Values |
|---|---|
| `BusinessType` | `Office`, `RetailShop`, `Restaurant`, `Workshop` |
| `QuoteStatus` | `PendingReview`, `ReadyToIssue`, `Issued`, `Rejected`, `Expired` |
| `PolicyStatus` | `Active`, `Cancelled`, `Expired` |
| `ReviewDecision` | `Approved`, `Rejected` |
| `VersionType` | `Issue`, `Endorsement` |
| `MovementType` | `Issue`, `Endorsement`, `Cancellation` |

## 2. Endpoints

| # | Method | Path | Purpose | Success | Req. |
|---|---|---|---|---|---|
| E1 | GET | `/api/catalogs` | Business types with rates, jurisdictions (with today's date in each), limits | 200 | R01 |
| E2 | POST | `/api/quotes` | Create a quote | 201 | R01 |
| E3 | GET | `/api/quotes` | List quotes (`search`, `status`, `page`, `pageSize`) | 200 | R06, R07 |
| E4 | GET | `/api/quotes/{quoteNumber}` | Quote detail | 200 | R01, R07 |
| E5 | POST | `/api/quotes/{quoteNumber}/approve` | Approve a quote under review | 200 | R07 |
| E6 | POST | `/api/quotes/{quoteNumber}/reject` | Reject a quote under review | 200 | R07 |
| E7 | POST | `/api/quotes/{quoteNumber}/issue` | Issue a policy from the quote | 201 | R02 |
| E8 | GET | `/api/policies` | Search policies (`search`, `status`, `page`, `pageSize`) | 200 | R06 |
| E9 | GET | `/api/policies/{policyNumber}` | Policy detail with versions and movements | 200 | R05 |
| E10 | POST | `/api/policies/{policyNumber}/endorsements` | Endorse the insured value | 201 | R03 |
| E11 | POST | `/api/policies/{policyNumber}/cancellation` | Cancel the policy | 201 | R04 |
| E12 | GET | `/api/review-rule` | Review rule in force | 200 | R07 |
| E13 | GET | `/api/review-rule/versions` | All versions of the review rule | 200 | R07 |
| E14 | PUT | `/api/review-rule` | Create a new version of the review rule | 201 | R07 |

## 3. Payloads

### E1 — `GET /api/catalogs`

```json
{
  "businessTypes": [
    { "code": "Office", "name": "Office", "ratePerThousand": 1.20 },
    { "code": "RetailShop", "name": "Retail shop", "ratePerThousand": 2.10 },
    { "code": "Restaurant", "name": "Restaurant", "ratePerThousand": 3.40 },
    { "code": "Workshop", "name": "Workshop", "ratePerThousand": 4.50 }
  ],
  "jurisdictions": [
    { "code": "ES", "name": "Spain", "timeZone": "Europe/Madrid", "today": "2026-12-05" },
    { "code": "CO", "name": "Colombia", "timeZone": "America/Bogota", "today": "2026-12-05" }
  ],
  "limits": {
    "minInsuredValue": 10000.00,
    "maxInsuredValue": 2000000.00,
    "maxStartDateDaysAhead": 60,
    "quoteValidityDays": 30,
    "minimumAnnualPremium": 150.00,
    "largeValueThreshold": 500000.00,
    "largeValueLoadingPercent": 10
  }
}
```

### E2 — `POST /api/quotes`

Request (header `X-Agent-Name: maria.lopez`):

```json
{
  "businessName": "La Bella Restaurant",
  "businessType": "Restaurant",
  "insuredValue": 600000.00,
  "startDate": "2026-12-15",
  "jurisdiction": "ES"
}
```

Response **201**, header `Location: /api/quotes/Q-000001` — body `QuoteDto`:

```json
{
  "quoteNumber": "Q-000001",
  "businessName": "La Bella Restaurant",
  "businessType": "Restaurant",
  "insuredValue": 600000.00,
  "jurisdiction": "ES",
  "timeZone": "Europe/Madrid",
  "startDate": "2026-12-15",
  "endDate": "2027-12-14",
  "annualPremium": 2244.00,
  "rating": {
    "ratePerThousand": 3.40,
    "largeValueLoadingApplied": true,
    "minimumPremiumApplied": false
  },
  "createdOn": "2026-12-05",
  "validUntil": "2027-01-04",
  "createdBy": "maria.lopez",
  "createdAtUtc": "2026-12-05T09:15:00Z",
  "status": "PendingReview",
  "requiresReview": true,
  "reviewReasons": [ "Restaurant with insured value above 500,000.00" ],
  "reviewRuleVersion": 1,
  "review": null,
  "policyNumber": null
}
```

After a decision, `review` is:

```json
{ "decision": "Approved", "decidedBy": "juan.perez", "decidedAtUtc": "2026-12-05T10:02:00Z", "comment": "Premises inspected." }
```

### E3 — `GET /api/quotes?search=bella&status=PendingReview&page=1&pageSize=10`

Response **200** — `PagedResult<QuoteSummaryDto>`:

```json
{
  "items": [
    {
      "quoteNumber": "Q-000001",
      "businessName": "La Bella Restaurant",
      "businessType": "Restaurant",
      "insuredValue": 600000.00,
      "annualPremium": 2244.00,
      "jurisdiction": "ES",
      "startDate": "2026-12-15",
      "validUntil": "2027-01-04",
      "status": "PendingReview",
      "createdBy": "maria.lopez"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

Ordered by creation instant, most recent first.

### E4 — `GET /api/quotes/{quoteNumber}`

Response **200** — `QuoteDto` (as E2).

### E5 / E6 — `POST /api/quotes/{quoteNumber}/approve` · `/reject`

Request (header `X-Agent-Name: juan.perez`):

```json
{ "comment": "Premises inspected." }
```

Response **200** — `QuoteDto` with `review` filled and the new `status`.

### E7 — `POST /api/quotes/{quoteNumber}/issue`

Request: no body (header `X-Agent-Name`).

Response **201**, header `Location: /api/policies/NGC-2026-000001` — body `PolicyDetailDto` (E9).

### E8 — `GET /api/policies?search=rest&status=Active&page=1&pageSize=10`

Response **200** — `PagedResult<PolicySummaryDto>`:

```json
{
  "items": [
    {
      "policyNumber": "NGC-2026-000001",
      "businessName": "La Bella Restaurant",
      "businessType": "Restaurant",
      "jurisdiction": "ES",
      "status": "Active",
      "startDate": "2026-12-15",
      "endDate": "2027-12-14",
      "currentInsuredValue": 600000.00,
      "premiumInForce": 2244.00
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

### E9 — `GET /api/policies/{policyNumber}`

Response **200** — `PolicyDetailDto`:

```json
{
  "policyNumber": "NGC-2026-000001",
  "quoteNumber": "Q-000001",
  "businessName": "La Bella Restaurant",
  "businessType": "Restaurant",
  "jurisdiction": "ES",
  "timeZone": "Europe/Madrid",
  "startDate": "2026-12-15",
  "endDate": "2027-12-14",
  "termDays": 365,
  "status": "Active",
  "cancellationEffectiveDate": null,
  "currentInsuredValue": 700000.00,
  "premiumInForce": 2618.00,
  "netPremium": 2445.86,
  "issuedBy": "maria.lopez",
  "issuedAtUtc": "2026-12-05T10:05:00Z",
  "versions": [
    {
      "versionNumber": 1, "type": "Issue", "effectiveDate": "2026-12-15",
      "insuredValue": 600000.00, "annualPremium": 2244.00,
      "recordedBy": "maria.lopez", "recordedAtUtc": "2026-12-05T10:05:00Z"
    },
    {
      "versionNumber": 2, "type": "Endorsement", "effectiveDate": "2027-06-01",
      "insuredValue": 700000.00, "annualPremium": 2618.00,
      "recordedBy": "maria.lopez", "recordedAtUtc": "2027-05-20T08:00:00Z"
    }
  ],
  "movements": [
    {
      "type": "Issue", "effectiveDate": "2026-12-15", "amount": 2244.00, "policyVersion": 1,
      "recordedBy": "maria.lopez", "recordedAtUtc": "2026-12-05T10:05:00Z",
      "reason": "Issued from quote Q-000001"
    },
    {
      "type": "Endorsement", "effectiveDate": "2027-06-01", "amount": 201.86, "policyVersion": 2,
      "recordedBy": "maria.lopez", "recordedAtUtc": "2027-05-20T08:00:00Z",
      "reason": "Customer added a second dining room"
    }
  ]
}
```


### E10 — `POST /api/policies/{policyNumber}/endorsements`

Request (header `X-Agent-Name`):

```json
{ "newInsuredValue": 700000.00, "effectiveDate": "2027-06-01", "reason": "Customer added a second dining room" }
```

Response **201** — `PolicyDetailDto` (E9) after the change.

### E11 — `POST /api/policies/{policyNumber}/cancellation`

Request (header `X-Agent-Name`):

```json
{ "effectiveDate": "2027-09-01", "reason": "Business closed" }
```

Response **201** — `PolicyDetailDto` (E9) with `status: "Cancelled"` and `cancellationEffectiveDate`.

### E12 — `GET /api/review-rule` · E13 — `GET /api/review-rule/versions`

`ReviewRuleDto` (E13 returns an array, newest first):

```json
{
  "version": 1,
  "maxInsuredValueWithoutReview": 1000000.00,
  "highRiskBusinessTypes": [ "Restaurant", "Workshop" ],
  "highRiskMaxInsuredValueWithoutReview": 500000.00,
  "description": "Review is required when the insured value is above 1,000,000.00, or above 500,000.00 for Restaurant or Workshop.",
  "createdBy": "system",
  "createdAtUtc": "2026-12-05T00:00:00Z",
  "reason": "Initial rule"
}
```

### E14 — `PUT /api/review-rule`

Request (header `X-Agent-Name`):

```json
{
  "maxInsuredValueWithoutReview": 800000.00,
  "highRiskBusinessTypes": [ "Restaurant", "Workshop" ],
  "highRiskMaxInsuredValueWithoutReview": 400000.00,
  "reason": "Underwriting tightened limits for 2027"
}
```

Response **201** — `ReviewRuleDto` of the new version.

## 4. Error format

Every error is an RFC 9457 ProblemDetails with content type `application/problem+json` and two extensions: `code` (stable, machine-readable) and `traceId`.

Validation failure:

```json
{
  "type": "https://northgate.example/errors/validation-failed",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "code": "VALIDATION_FAILED",
  "errors": {
    "insuredValue": [ "Insured value must be between 10,000.00 and 2,000,000.00." ],
    "startDate": [ "Start date must be between 2026-12-05 and 2027-02-03." ]
  },
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"
}
```

Business rule violation:

```json
{
  "type": "https://northgate.example/errors/quote-expired",
  "title": "The quote has expired.",
  "status": 422,
  "code": "QUOTE_EXPIRED",
  "detail": "Quote Q-000001 was valid until 2027-01-04.",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"
}
```

`type` is `https://northgate.example/errors/` + the code in kebab-case.

## 5. Error catalog

HTTP status policy:

- **400** — the request is malformed or a field is invalid.
- **404** — the resource does not exist.
- **409** — the operation conflicts with the current state of the resource caused by a previous action (already issued, already reviewed, no longer active, concurrent change).
- **422** — the request is well-formed but violates a business rule.
- **500** — unexpected error; no internal details.

| Code | HTTP | Meaning | Endpoints |
|---|---|---|---|
| `VALIDATION_FAILED` | 400 | One or more fields are invalid; see `errors` | E2, E3, E5, E6, E8, E10, E11, E14 |
| `AGENT_NAME_REQUIRED` | 400 | `X-Agent-Name` missing or blank | All POST / PUT |
| `QUOTE_NOT_FOUND` | 404 | No quote with that number | E4–E7 |
| `POLICY_NOT_FOUND` | 404 | No policy with that number | E9–E11 |
| `QUOTE_ALREADY_ISSUED` | 409 | The quote already became a policy | E5–E7 |
| `QUOTE_ALREADY_REVIEWED` | 409 | The quote was already approved or rejected | E5, E6 |
| `POLICY_NOT_ACTIVE` | 409 | The policy is Cancelled or Expired | E10, E11 |
| `CONCURRENCY_CONFLICT` | 409 | Another change to the same quote, policy or review rule was saved first; reload and retry | E5, E6, E7, E10, E11, E14 |
| `QUOTE_EXPIRED` | 422 | Today is after the quote's `validUntil` | E5–E7 |
| `QUOTE_START_DATE_IN_PAST` | 422 | The quote's start date is before today; re-quote | E7 |
| `QUOTE_REVIEW_PENDING` | 422 | The quote requires review and has no decision | E7 |
| `QUOTE_REJECTED` | 422 | The quote was rejected in review | E7 |
| `QUOTE_REVIEW_NOT_REQUIRED` | 422 | The quote does not require review | E5, E6 |
| `REVIEWER_MUST_DIFFER_FROM_CREATOR` | 422 | Four-eyes: the reviewer created the quote | E5, E6 |
| `EFFECTIVE_DATE_IN_PAST` | 422 | Effective date before today | E10, E11 |
| `EFFECTIVE_DATE_OUTSIDE_TERM` | 422 | Effective date outside the policy term | E10, E11 |
| `EFFECTIVE_DATE_BEFORE_LAST_CHANGE` | 422 | Effective date before the latest version's effective date | E10, E11 |
| `INSURED_VALUE_UNCHANGED` | 422 | The new insured value equals the current one | E10 |
| `ENDORSEMENT_REQUIRES_REVIEW` | 422 | The increase brings the insured value into review territory; cancel and re-quote | E10 |
| `INTERNAL_ERROR` | 500 | Unexpected error; report the `traceId` | Any |

Errors produced by the framework itself (unknown route, wrong HTTP method, unsupported content type) use the same format with the codes `NOT_FOUND` (404), `METHOD_NOT_ALLOWED` (405) and `UNSUPPORTED_MEDIA_TYPE` (415).

## 6. Frontend screens

| Screen | Route | Uses | Requirements |
|---|---|---|---|
| Agent name prompt (stored in the browser; shown and changeable in the header) | on first visit | — | NFR1 |
| Policy search (landing page) | `/policies` | E8 | R06 |
| Policy detail: data, versions, movements, Endorse and Cancel forms | `/policies/:policyNumber` | E9, E10, E11 | R03, R04, R05 |
| New quote: form with rates, limits and review rule in force; result | `/quotes/new` | E1, E2, E12 | R01, R07 |
| Quote list (default filter: PendingReview) | `/quotes` | E3 | R06, R07 |
| Quote detail: Approve, Reject, Issue | `/quotes/:quoteNumber` | E4–E7 | R02, R07 |
| Review rule: in force, history, change form | `/review-rule` | E12–E14 | R07 |
