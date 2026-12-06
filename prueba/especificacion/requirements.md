# Requirements and acceptance criteria

Conventions used in this document:

- Amounts are EUR with two decimals. Dates are `yyyy-MM-dd`.
- Unless stated otherwise, examples use jurisdiction **ES** (`Europe/Madrid`) and **today = 2026-12-05** in that jurisdiction.
- "Today" always means the calendar date in the time zone of the quote's or policy's jurisdiction (assumption A4).
- Error codes refer to the catalog in [api-contract.md](api-contract.md#5-error-catalog).

---

## 1. Business rules

### BR-P — Annual premium (rating)

| Id | Rule |
|---|---|
| BR-P1 | `base = insuredValue ÷ 1,000 × rate(businessType)` |
| BR-P2 | If `insuredValue` is **strictly greater than** 500,000.00, `loaded = base × 1.10`; otherwise `loaded = base`. |
| BR-P3 | `rounded = ceiling(loaded)` to the cent (any fraction of a cent rounds up). Calculation uses `decimal`, no intermediate rounding. |
| BR-P4 | `annualPremium = max(rounded, 150.00)` |
| BR-P5 | Rates per 1,000: Office 1.20 · RetailShop 2.10 · Restaurant 3.40 · Workshop 4.50 |
| BR-P6 | `insuredValue` is between 10,000.00 and 2,000,000.00 inclusive, with at most two decimals. |

Reference cases (all must be covered by unit tests):

| # | Business type | Insured value | Calculation | Annual premium |
|---|---|---:|---|---:|
| P-1 | Office | 10,000.00 | 12.00 → minimum | **150.00** |
| P-2 | Office | 100,000.00 | 120.00 → minimum | **150.00** |
| P-3 | Office | 125,000.00 | 150.00 exactly | **150.00** |
| P-4 | Office | 125,001.00 | 150.0012 → ceiling | **150.01** |
| P-5 | RetailShop | 200,000.00 | 420.00 | **420.00** |
| P-6 | Restaurant | 123,457.00 | 419.7538 → ceiling | **419.76** |
| P-7 | Workshop | 500,000.00 | 2,250.00 (not above 500,000: no loading) | **2,250.00** |
| P-8 | Workshop | 500,001.00 | 2,250.0045 × 1.10 = 2,475.00495 → ceiling | **2,475.01** |
| P-9 | Restaurant | 600,000.00 | 2,040.00 × 1.10 | **2,244.00** |
| P-10 | Restaurant | 1,000,000.00 | 3,400.00 × 1.10 | **3,740.00** |
| P-11 | Office | 2,000,000.00 | 2,400.00 × 1.10 | **2,640.00** |

### BR-T — Term

| Id | Rule |
|---|---|
| BR-T1 | `endDate = startDate.AddYears(1).AddDays(-1)` |
| BR-T2 | `termDays = endDate − startDate + 1` (365 or 366) |
| BR-T3 | A start date of 29 February ends on 27 February of the next year (assumption A10). |

| # | Start | End | Term days |
|---|---|---|---:|
| T-1 | 2027-01-15 | 2028-01-14 | 365 |
| T-2 | 2027-03-15 | 2028-03-14 | 366 (contains 2028-02-29) |
| T-3 | 2028-02-29 | 2029-02-27 | 365 |

### BR-PR — Proration

| Id | Rule |
|---|---|
| BR-PR1 | `daysRemaining = endDate − effectiveDate + 1` (the effective day counts as remaining). |
| BR-PR2 | Endorsement movement = `(newAnnualPremium − premiumInForce) × daysRemaining ÷ termDays` |
| BR-PR3 | Cancellation movement = `−(premiumInForce × daysRemaining ÷ termDays)` |
| BR-PR4 | Multiply first, divide second, round **once** to two decimals, **half away from zero**. |
| BR-PR5 | `premiumInForce` is the annual premium of the latest policy version. |
| BR-PR6 | A positive amount is an additional premium (charge); a negative amount is a return premium (refund). |

Policy 2027-01-01 → 2027-12-31 (365 days), premium in force 1,000.00:

| # | Operation | Effective | Days remaining | Calculation | Movement |
|---|---|---|---:|---|---:|
| PR-1 | Endorse to premium 1,500.00 | 2027-07-02 | 183 | 500 × 183 ÷ 365 = 250.6849… | **+250.68** |
| PR-2 | Endorse to premium 800.00 | 2027-07-02 | 183 | −200 × 183 ÷ 365 = −100.2739… | **−100.27** |
| PR-3 | Cancel | 2027-07-02 | 183 | −1,000 × 183 ÷ 365 = −501.3698… | **−501.37** |
| PR-4 | Cancel | 2027-01-01 | 365 | −1,000 × 365 ÷ 365 | **−1,000.00** |
| PR-5 | Cancel | 2027-12-31 | 1 | −1,000 × 1 ÷ 365 = −2.7397… | **−2.74** |
| PR-6 | After PR-1, cancel (premium in force 1,500.00) | 2027-10-01 | 92 | −1,500 × 92 ÷ 365 = −378.0821… | **−378.08** |

Consistency check for PR-1 + PR-6: net premium = 1,000.00 + 250.68 − 378.08 = **872.60**, equal to the earned premium 1,000 × 182/365 + 1,500 × 91/365 = 498.63 + 373.97.

### BR-D — Dates and time zones

| Id | Rule |
|---|---|
| BR-D1 | "Today" for a quote or policy = current UTC instant converted to the time zone of its jurisdiction, date part. |
| BR-D2 | `expiresAtUtc` of a policy = 00:00 local time of `endDate + 1` in its time zone, converted to UTC. Stored at issue. |

| # | Case | Expected |
|---|---|---|
| D-1 | At 2026-12-06T00:30Z, "today" in ES (UTC+1) | 2026-12-06 |
| D-2 | At 2026-12-06T00:30Z, "today" in CO (UTC−5) | 2026-12-05 |
| D-3 | `expiresAtUtc` of an ES policy ending 2027-12-14 | 2027-12-14T23:00:00Z |
| D-4 | `expiresAtUtc` of a CO policy ending 2027-12-14 | 2027-12-15T05:00:00Z |

### BR-R — Quote review rule (R07)

| Id | Rule |
|---|---|
| BR-R1 | A quote **requires review** if `insuredValue > maxInsuredValueWithoutReview` **or** (`businessType ∈ highRiskBusinessTypes` **and** `insuredValue > highRiskMaxInsuredValueWithoutReview`). |
| BR-R2 | Rule version 1 (seeded): `maxInsuredValueWithoutReview = 1,000,000.00`, `highRiskBusinessTypes = [Restaurant, Workshop]`, `highRiskMaxInsuredValueWithoutReview = 500,000.00`. |
| BR-R3 | **Why:** above 1,000,000 the exposure is more than half the maximum insurable value, so a data-entry error is expensive; Restaurant and Workshop carry the highest rates (kitchens and machinery: fire risk), and 500,000 is the threshold at which the tariff itself adds the large-value loading. |
| BR-R4 | Every reason that applies is stored on the quote as text, together with the rule version used (assumption A9). |
| BR-R5 | The rule is versioned and append-only. A change creates a new version with who, when and why; the latest version is the one in force. |
| BR-R6 | Validation of a new version: both thresholds between 10,000.00 and 2,000,000.00; `highRiskBusinessTypes` contains only known business types (may be empty); `reason` is required. |

| # | Business type | Insured value | Requires review | Reasons |
|---|---|---:|---|---|
| R-1 | Office | 1,000,000.00 | No | — |
| R-2 | Office | 1,000,001.00 | Yes | Insured value above 1,000,000.00 |
| R-3 | Restaurant | 500,000.00 | No | — |
| R-4 | Restaurant | 500,001.00 | Yes | Restaurant with insured value above 500,000.00 |
| R-5 | Workshop | 1,200,000.00 | Yes | Both reasons |
| R-6 | RetailShop | 800,000.00 | No | — |

---

## 2. Statuses

### Quote status (derived, evaluated in this order)

| Status | Condition | Can be issued |
|---|---|---|
| `Issued` | A policy was issued from it | No |
| `Rejected` | A reviewer rejected it | No |
| `Expired` | today > `validUntil` | No |
| `PendingReview` | Requires review and has no decision | No |
| `ReadyToIssue` | Does not require review, or was approved | Yes (if its start date ≥ today) |

### Policy status

| Status | Condition | Stored / derived |
|---|---|---|
| `Active` | Not cancelled and `expiresAtUtc` > now (includes policies not yet started, A6) | Stored |
| `Cancelled` | A cancellation was recorded (from that moment, whatever its effective date) | Stored, with `cancellationEffectiveDate` |
| `Expired` | Stored `Active` and `expiresAtUtc` ≤ now | Derived |

---

## 3. Functional requirements

### R01 — Quote

Input: business name, business type, insured value, start date, jurisdiction. Header `X-Agent-Name`.

| Id | Acceptance criterion |
|---|---|
| AC-01.1 | Given valid input, the API returns **201** with a quote number `Q-` + 6 digits, the annual premium per BR-P, `createdOn` = today, `validUntil = createdOn + 30 days`, `endDate` per BR-T, and the review result per BR-R. |
| AC-01.2 | Each reference case P-1 … P-11 produces exactly the expected annual premium. |
| AC-01.3 | `businessName` is required, 2–200 characters after trimming; otherwise **400** `VALIDATION_FAILED` with an error on `businessName`. |
| AC-01.4 | `businessType` must be Office, RetailShop, Restaurant or Workshop; otherwise **400** on `businessType`. |
| AC-01.5 | `insuredValue` 9,999.99 and 2,000,000.01 are rejected with **400** on `insuredValue`; 10,000.00 and 2,000,000.00 are accepted. |
| AC-01.6 | `startDate` 2026-12-05 (today) and 2027-02-03 (today + 60) are accepted; 2026-12-04 and 2027-02-04 are rejected with **400** on `startDate`. |
| AC-01.7 | The start-date window is evaluated in the jurisdiction's time zone: at 2026-12-06T00:30Z a start date of 2026-12-05 is rejected for ES and accepted for CO (D-1, D-2). |
| AC-01.8 | A jurisdiction not in the catalog is rejected with **400** on `jurisdiction`. |
| AC-01.9 | A missing or blank `X-Agent-Name` is rejected with **400** `AGENT_NAME_REQUIRED`. |
| AC-01.10 | The response includes the rating breakdown: rate per 1,000, whether the large-value loading and the minimum premium were applied. |
| AC-01.11 | **UI:** the quote form shows the rates, the limits and the review rule in force before submitting, and shows the premium, validity and review result after submitting. |

### R02 — Issue

| Id | Acceptance criterion |
|---|---|
| AC-02.1 | Issuing a `ReadyToIssue` quote whose start date ≥ today returns **201** with a policy number `NGC-<year of issue>-` + 6 digits (one sequence, not reset yearly), status `Active`, version 1 with the quote's insured value and **exactly the quote's annual premium**, and an `Issue` movement of `+annualPremium` effective on the start date with reason `Issued from quote Q-xxxxxx`. |
| AC-02.2 | The policy inherits business name, business type, jurisdiction, time zone, start and end dates from the quote. |
| AC-02.3 | A quote created 2026-12-05 can be issued on 2027-01-04 and fails on 2027-01-05 with **422** `QUOTE_EXPIRED`. |
| AC-02.4 | Issuing a quote twice fails the second time with **409** `QUOTE_ALREADY_ISSUED`; at most one policy exists per quote, also under concurrent requests (unique constraint). |
| AC-02.5 | Issuing a quote whose start date < today fails with **422** `QUOTE_START_DATE_IN_PAST`. |
| AC-02.6 | Issuing a `PendingReview` quote fails with **422** `QUOTE_REVIEW_PENDING`; a `Rejected` quote fails with **422** `QUOTE_REJECTED`. |
| AC-02.7 | Unknown quote number: **404** `QUOTE_NOT_FOUND`. |

### R03 — Endorsement

Input: new insured value, effective date, reason. Header `X-Agent-Name`.

| Id | Acceptance criterion |
|---|---|
| AC-03.1 | On an `Active` policy with a valid request the API returns **201**: a new version (number + 1) with the new insured value, the new annual premium per BR-P (same business type), and an `Endorsement` movement per BR-PR. |
| AC-03.2 | Cases PR-1 and PR-2 produce exactly +250.68 and −100.27. |
| AC-03.3 | Effective date < today: **422** `EFFECTIVE_DATE_IN_PAST`. |
| AC-03.4 | Effective date outside [startDate, endDate]: **422** `EFFECTIVE_DATE_OUTSIDE_TERM`. |
| AC-03.5 | Effective date earlier than the effective date of the latest version: **422** `EFFECTIVE_DATE_BEFORE_LAST_CHANGE`. The same date is allowed. |
| AC-03.6 | New insured value equal to the current one: **422** `INSURED_VALUE_UNCHANGED`. |
| AC-03.7 | New insured value outside 10,000.00–2,000,000.00: **400** `VALIDATION_FAILED`. |
| AC-03.8 | Insured value changes but premium does not (Office 50,000 → 60,000, both 150.00): version created and movement of **0.00** recorded (D10). |
| AC-03.9 | `Cancelled` or `Expired` policy: **409** `POLICY_NOT_ACTIVE`. |
| AC-03.10 | `reason` is required (1–500 characters): otherwise **400**. |
| AC-03.11 | An endorsement that **increases** the insured value to a level that requires review under the rule in force (BR-R1) fails with **422** `ENDORSEMENT_REQUIRES_REVIEW` and the response lists the reasons. Examples with rule v1: Restaurant 400,000 → 900,000 rejected; Restaurant 600,000 (approved quote) → 650,000 rejected; Restaurant 900,000 → 450,000 accepted (decrease); Office 400,000 → 900,000 accepted (below thresholds). |

### R04 — Cancellation

Input: effective date, reason. Header `X-Agent-Name`.

| Id | Acceptance criterion |
|---|---|
| AC-04.1 | On an `Active` policy with a valid request the API returns **201**: status `Cancelled`, `cancellationEffectiveDate` set, and a `Cancellation` movement per BR-PR3. |
| AC-04.2 | Cases PR-3, PR-4, PR-5 and PR-6 produce exactly −501.37, −1,000.00, −2.74 and −378.08. |
| AC-04.3 | Effective date rules AC-03.3, AC-03.4 and AC-03.5 apply with the same error codes. |
| AC-04.4 | Cancelling a `Cancelled` or `Expired` policy: **409** `POLICY_NOT_ACTIVE`. |
| AC-04.5 | Endorsing a cancelled policy (also before its cancellation effective date): **409** `POLICY_NOT_ACTIVE`. |
| AC-04.6 | `reason` is required (1–500 characters): otherwise **400**. |

### R05 — History

| Id | Acceptance criterion |
|---|---|
| AC-05.1 | `GET` a policy returns its data, status, current insured value, **premium in force** (BR-PR5), **net premium** (sum of all movements), all versions in order and all movements in order. |
| AC-05.2 | Each movement shows type, effective date, amount, **recorded by, recorded at and reason**. |
| AC-05.3 | Each version shows number, type (Issue / Endorsement), effective date, insured value, annual premium, recorded by and recorded at. |
| AC-05.4 | After PR-1 + PR-6 the policy shows 2 versions, 3 movements (+1,000.00, +250.68, −378.08), premium in force 1,500.00 and net premium 872.60. |
| AC-05.5 | Unknown policy number: **404** `POLICY_NOT_FOUND`. |
| AC-05.6 | **UI:** the policy page shows status as a coloured badge with a tooltip explaining it, the jurisdiction and its time zone, and offers Endorse and Cancel only when the policy is `Active`. |

### R06 — Search

| Id | Acceptance criterion |
|---|---|
| AC-06.1 | `search` matches, case-insensitively and partially, the policy number **or** the business name ("rest" finds "La Bella Restaurant"; "ngc-2026-0001" finds "NGC-2026-000123"). |
| AC-06.2 | `status` filters by `Active`, `Cancelled` or `Expired` (Expired per D12); omitted means all. |
| AC-06.3 | Defaults `page = 1`, `pageSize = 10`; `pageSize` > 50 or < 1, or `page` < 1: **400** `VALIDATION_FAILED`. |
| AC-06.4 | The response includes `items`, `page`, `pageSize`, `totalCount`, `totalPages`; results are ordered by issue instant, most recent first. |
| AC-06.5 | No match returns **200** with an empty `items` list. |
| AC-06.6 | Quotes can be listed with the same pagination and filtered by quote status and by search (quote number or business name), so reviewers can find `PendingReview` quotes. |

### R07 — Review of quotes

| Id | Acceptance criterion |
|---|---|
| AC-07.1 | Cases R-1 … R-6 produce exactly the expected review result and reasons. |
| AC-07.2 | A quote that requires review is created as `PendingReview`, with its reasons and the rule version used. |
| AC-07.3 | Approve or reject requires a comment (1–500 characters) and records decision, who and when. Approved → `ReadyToIssue`; rejected → `Rejected`. |
| AC-07.4 | **Four-eyes:** if `X-Agent-Name` equals the quote creator (case-insensitive, trimmed): **422** `REVIEWER_MUST_DIFFER_FROM_CREATOR`. |
| AC-07.5 | Reviewing a quote that does not require review: **422** `QUOTE_REVIEW_NOT_REQUIRED`. Reviewing an already decided quote: **409** `QUOTE_ALREADY_REVIEWED`. Reviewing an expired quote: **422** `QUOTE_EXPIRED`. |
| AC-07.6 | `GET /api/review-rule` returns the version in force with a human-readable description; `GET /api/review-rule/versions` returns all versions. |
| AC-07.7 | `PUT /api/review-rule` with valid values creates version n + 1 with who, when and why; quotes created afterwards use it; existing quotes keep their result (A9). Invalid values: **400**. |
| AC-07.8 | **UI:** the quote form shows the rule in force; a quote that requires review shows a "Requires review" badge with its reasons and the Issue action disabled; a page shows the rule, its history and a form to change it. |

---

## 4. Non-functional requirements

### NFR1 — Traceability

| Id | Acceptance criterion |
|---|---|
| AC-N1.1 | Every premium movement stores `recordedBy` (from `X-Agent-Name`), `recordedAtUtc` and `reason`; none can be empty. |
| AC-N1.2 | The API exposes no endpoint to update or delete quotes' review decisions, policy versions, premium movements or review-rule versions. |
| AC-N1.3 | A direct SQL `UPDATE` or `DELETE` on the premium movements, policy versions or review-rule versions tables fails (database triggers). Verified by an integration test. |
| AC-N1.4 | Corrections are made by new compensating records, never by editing history. |

### NFR2 — Errors

| Id | Acceptance criterion |
|---|---|
| AC-N2.1 | Every 4xx and 5xx response has content type `application/problem+json` and the format of [api-contract.md §4](api-contract.md#4-error-format), including `code` and `traceId`. |
| AC-N2.2 | Validation failures (400) include an `errors` object keyed by field name (camelCase), with one or more messages per field. |
| AC-N2.3 | Unexpected errors return **500** `INTERNAL_ERROR` without stack traces or internal details. |
| AC-N2.4 | **UI:** field errors are shown under their field; business errors are shown in a visible message with a user-oriented text taken from a code → message dictionary (fallback: the `title` from the API); unexpected errors show "Unexpected error. Reference: {traceId}". HTTP status numbers are not shown to the agent. |

### Other

| Id | Requirement |
|---|---|
| NFR3 | Business rules (BR-P, BR-T, BR-PR, BR-D, BR-R) are covered by unit tests with a fixed clock; every endpoint has at least one integration test for its success path and its main error codes. |
| NFR4 | The backend and the frontend run together from a clean checkout following the root README; the database is created and seeded automatically on first start. |
| NFR5 | Concurrent changes to the same quote, policy or review rule are detected (optimistic concurrency and unique indexes): the second write fails with **409** `CONCURRENCY_CONFLICT`. |
