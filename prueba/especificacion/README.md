# Northgate Cover — Small Business Policies: Specification

| | |
|---|---|
| Status | Approved for implementation |
| Date | 2026-12-05 |
| Source | `prueba/ENUNCIADO.md` (R01–R07, NFR1–NFR2) |

This specification was written **before** the implementation. It is the reference that code, tests and AI-generated output are checked against.

| Document | Content |
|---|---|
| [README.md](README.md) (this file) | Scope, users, assumptions, key decisions, out of scope |
| [requirements.md](requirements.md) | Business rules and requirements with measurable acceptance criteria |
| [api-contract.md](api-contract.md) | Frontend ↔ backend contract: endpoints, payloads, error format and error catalog |

---

## 1. Goal

Give Northgate's agents one web application to **quote, issue, endorse, cancel, search and review** small business policies, so that every agent obtains the **same numbers** for the same inputs (today they price in spreadsheets and disagree).

- Frontend: Angular single-page application.
- Backend: .NET 10 Web API. The frontend uses it for all data and actions.
- Persistence: SQLite through Entity Framework Core (see decision D1).

## 2. Users

A single role: **agent**. Authentication is out of scope. The agent identifies themselves by name in the application; the name is sent with every write operation and stored for traceability (see A7).

## 3. Scope

| In scope | Requirement |
|---|---|
| Create a quote and obtain its annual premium | R01 |
| Review (approve / reject) quotes that require it; view and change the review rule | R07 |
| Issue a policy from a valid quote | R02 |
| Endorse the insured value of an active policy | R03 |
| Cancel an active policy | R04 |
| View a policy with its versions, premium movements and premium in force | R05 |
| Search and filter policies, paginated; list quotes, paginated | R06 |
| Who / when / why on every premium movement; history cannot be altered | NFR1 |
| One machine-readable error format; meaningful messages in the UI | NFR2 |

## 4. Out of scope

| Item | Note |
|---|---|
| Authentication, real roles and permissions (e.g. Agent, Reviewer, Auditor with different permissions over the system and over each action of the flow) | One agent role, as allowed by the statement. Identity is a declared name (A7) |
| Global audit log screen (all movements of all policies, filtered by agent and date) | Traceability is guaranteed in the data and visible per policy in R05 |
| Currencies other than EUR, per-jurisdiction rates, taxes or regulation | A3 |
| Endorsements of anything other than the insured value | As stated |
| Renewals, reinstatement of cancelled policies, claims, payments, documents | Not requested |
| Editing or deleting quotes, policies, versions or movements | NFR1: history is append-only |

## 5. Assumptions

| Id | Assumption |
|---|---|
| A1 | **Single currency: EUR**, two decimals, for every jurisdiction. One rate table for all. |
| A2 | **Jurisdiction.** The agent selects the jurisdiction of the risk when quoting, from a configured catalog. The policy inherits it. Each jurisdiction has exactly one time zone (countries with several time zones are split by region, ISO 3166-2, e.g. `US-NY`). |
| A3 | Jurisdiction affects **dates only** (time zone). It does not change currency, rates or rules. |
| A4 | **"Today" is the calendar date in the time zone of the jurisdiction** of the quote or policy, never the agent's local time. A coverage day starts at 00:00 local time of the jurisdiction. |
| A5 | Business dates (start, end, effective, valid-until) are **dates without time**. Recording instants (`recordedAtUtc`) are UTC and shown in the agent's local time. |
| A6 | A policy issued with a future start date is **Active** before its start (the statement defines only Active, Cancelled and Expired). |
| A7 | **Identity without authentication:** the frontend asks for the agent's name and sends it in the `X-Agent-Name` header. With real authentication the name would come from the token. |
| A8 | R07 is defined for quotes. To prevent an endorsement from bypassing it, an endorsement that **increases** the insured value to a level that requires review under the rule in force is rejected; the agent cancels and re-quotes so that the new quote goes through review (D14). |
| A9 | A quote is evaluated against the review rule **at creation time**; later rule changes do not affect existing quotes. |
| A10 | Starting a term on 29 February: the "same calendar date one year later" is taken as 28 February, so the term ends on 27 February (365 days). This is .NET `AddYears(1)` behaviour. |

## 6. Key decisions

| Id | Decision | Reason |
|---|---|---|
| D1 | **SQLite + EF Core** | Zero installation, works from a clean checkout, file-based, enough for the volume of the exercise. EF Core migrations make it replaceable by SQL Server by changing the provider. |
| D2 | **Layered architecture** (Domain / Application / Infrastructure / Transversal / Services), 14 projects + 2 test projects | It is the archetype the author uses and can defend; business rules live in the domain and are unit-tested without a database. |
| D3 | **Annual premium rounded up (ceiling) to the cent**; prorated amounts rounded half away from zero | The annual premium is never below what the tariff dictates; prorations are neutral for charges and refunds. |
| D4 | **Proration by days, effective day included**, over the actual days of the term (365 or 366) | Literal reading of "proportional to the days remaining". |
| D5 | A quote whose start date has passed **cannot be issued**; the agent re-quotes | Issuing would give retroactive cover (cover for damage that may already have occurred) or silently change the offered term. |
| D6 | **Review rule stored in the database, versioned and append-only**, changeable at runtime through the API/UI | The business changes it without a deployment and every change has who / when / why, like premium movements. |
| D7 | **Four-eyes review:** the agent who approves or rejects a quote must differ from the agent who created it | Basic segregation of duties at almost no cost. |
| D8 | **Append-only history** enforced in three layers: domain (no mutators), API (no update/delete endpoints), database (SQLite triggers abort UPDATE/DELETE on history tables) | NFR1; the trigger also protects against access that bypasses the application. |
| D9 | **RFC 9457 ProblemDetails** with a stable `code` extension for every error | NFR2; standard format, built into ASP.NET Core; the frontend maps `code` to a user message. |
| D10 | Zero-amount movements **are recorded** (e.g. an endorsement that changes the insured value but not the premium because both are at the minimum) | Every change of a policy must leave a trace. |
| D11 | A cancellation sets the policy to **Cancelled immediately**, showing its effective date | No intermediate "scheduled cancellation" state; no further endorsements are possible. |
| D12 | Policy expiry is evaluated through a stored **`expiresAtUtc`** instant (00:00 local time of the day after the end date, converted to UTC) | "Expired" depends on each policy's time zone; a UTC instant lets the database filter and paginate by status. |
| D13 | Business rules live **only in the backend**; the frontend replicates simple field validation for immediate feedback | Single source of truth for pricing (the problem Northgate has today). |
| D14 | **Endorsements cannot bypass review:** an increase of the insured value that requires review under the rule in force is rejected (`ENDORSEMENT_REQUIRES_REVIEW`). This applies even when the original quote was approved. Decreases are always allowed. | Otherwise R07 is bypassed by quoting low and endorsing high. A "pending review" endorsement flow was discarded: new state and workflow, out of the time box. |

## 7. Configuration

| Setting | Default | Changed by |
|---|---|---|
| `ConnectionStrings:NorthgateConnection` | `Data Source=northgate.db` | Deployment |
| `Jurisdictions` (catalog) | ES, PT, CO, MX, US-NY, US-IL, US-CA, CA-ON, CA-BC | Deployment (add a line). Validated at startup: an unknown time zone stops the API. |
| Review rule | Version 1 seeded in the database (see requirements BR-R) | Agents at runtime through `PUT /api/review-rule` |

Rates, limits, quote validity and term length are **fixed by the statement** and are constants of the domain, not configuration.
