# Technical Assessment — Submission

This repository is your submission. Fill in this README, the questionnaire answers, and the technical exercise, then send us the repository URL.

## Before you start

- **The repository will be public.** Do not include any confidential information, in particular nothing that belongs to your current or previous employers.
- **Do not include your CV** or personal data (phone, address, national ID). Your CV is sent to us separately.
- **AI use.** The questionnaire is solved individually and without AI tools. The technical exercise requires AI tools, working from a specification. Declare what you used in the sections below.
- You are responsible for everything you deliver. In the interview you will be asked to explain it.

## What to deliver and where

| Part | Where | Indicative time |
|------|-------|-----------------|
| Questionnaire (16 scenarios) | Answers go in `cuestionario/respuestas.md`; the scenarios are in `cuestionario/PREGUNTAS.md` | 2-3 hours |
| Technical exercise | Statement in `prueba/ENUNCIADO.md`; your specification in `prueba/especificacion/`, backend code in `prueba/src/backend/`, frontend code in `prueba/src/frontend/`, tests in `prueba/tests/` | about 4 hours |
| This README | Complete every section below | included above |
| **Total** | | **about 6-7 hours** |

Use your own pace: commit as you work. Your commit history is part of what we read.

---

## AI tools used

| Tool | Model | Used for |
|---|---|---|
| Claude Code (VS Code extension) | Claude Opus 5.5 | **Specification:** drafting `prueba/especificacion/` from decisions the author took one by one (every business rule, rounding, date and status decision was proposed with options and approved or changed by the author before any code was written). **Code:** backend (.NET 10) and frontend (Angular 22). **Tests:** backend unit and integration tests, frontend unit tests. **Review:** recalculating the examples of the specification, checking that the screens and errors match the contract, running the whole flow against the running API. |
| *frontend-design* skill (Anthropic, `anthropics/skills`) | — | Design guidance for the visual pass of the frontend, applied by Claude Code: a short design plan (palette, type, one emphasised element) approved by the author before building, and its checklist of generic patterns to avoid. |
| Python (no AI) | — | Independent recalculation of expected amounts before deciding whether a failing test or the code was wrong (see *Corrections*). |

**[PENDING — author to complete: questionnaire. State here whether any AI tool was used for the questionnaire.]**

Everything delivered was read, run and checked by the author, who is responsible for it.

## Specification summary

The specification is in [`prueba/especificacion/`](prueba/especificacion/) and was committed **before** the code (commits `92c8cf6` and `8587cad`):

| File | Content |
|---|---|
| [README.md](prueba/especificacion/README.md) | Goal, users, scope and out of scope, assumptions A1–A10, decisions D1–D14, configuration |
| [requirements.md](prueba/especificacion/requirements.md) | Business rules (premium, term, proration, endorsements, review), statuses, acceptance criteria per requirement (AC-01.x … AC-07.x, AC-N1.x, AC-N2.x) |
| [api-contract.md](prueba/especificacion/api-contract.md) | 14 endpoints with payloads, error format, error catalog with HTTP status policy, the 7 frontend screens |

**Scope.** One web application for Northgate's agents to quote (R01), issue (R02), endorse the insured value (R03), cancel (R04), view the history (R05), search (R06) and review quotes above a threshold (R07), with who/when/why on every movement and an unalterable history (NFR1) and one machine-readable error format with meaningful messages in the UI (NFR2). Pricing lives only in the backend, so every agent gets the same numbers.

**Main rules** (all in `requirements.md`):

- Annual premium = insured value ÷ 1,000 × rate of the business type, +10 % above 500,000, **rounded up to the cent**, minimum 150.00.
- Term of one year: end = start + 1 year − 1 day. Start date from today to today + 60 days. A quote is valid 30 days.
- Endorsements and cancellations are prorated by days remaining (effective day included) over the actual days of the term, rounded half away from zero. Zero-amount movements are recorded.
- Review is required above 1,000,000, or above 500,000 for Restaurant and Workshop. The rule is versioned in the database and changeable from the UI. The reviewer must be a different agent from the creator (four-eyes).

**Main assumptions.** Single currency EUR (A1). The agent selects the jurisdiction of the risk from a catalog (ES, PT, CO, MX, US-NY, US-IL, US-CA, CA-ON, CA-BC); it only affects dates: **"today" is the date in the jurisdiction's time zone** (A2–A4). A policy with a future start is Active (A6). Identity is a declared agent name sent in the `X-Agent-Name` header, no authentication (A7). An endorsement cannot raise the insured value into review territory (A8 / D14).

## Decisions taken

The full list with reasons is in the specification (D1–D14). The most significant:

| Decision | Why |
|---|---|
| **Specification first, then code checked against it** | The acceptance criteria are the test names (e.g. `AC03_4_…`), so each rule is traceable from the spec to a test. |
| **Layered architecture of 14 projects + 2 test projects** (Domain, Application, Infrastructure, Transversal, Services), based on an archetype the author has used often | The author can explain and defend every layer. Inside it, the archetype was adapted: rich domain (entities enforce their rules, unit-tested without a database), EF Core instead of Dapper, no authentication, ProblemDetails instead of a response wrapper. |
| **SQLite + EF Core**, database created, migrated and seeded on first start | Runs from a clean checkout with no installation; replaceable by SQL Server by changing the provider. |
| **Append-only history enforced in three layers**: domain (no mutators), API (no update/delete), database (SQLite triggers abort UPDATE/DELETE on history tables) | NFR1 holds even for access that bypasses the application. |
| **Optimistic concurrency** (row version on policies and quotes, unique index quote → policy) | Two agents issuing the same quote or endorsing the same policy at the same time: one wins, the other gets `409 CONCURRENCY_CONFLICT`. |
| **Time zone per jurisdiction**, with a stored `expiresAtUtc` per quote/policy | "Today" and "expired" depend on the jurisdiction; a UTC instant lets the database filter and paginate by status. |
| **Annual premium rounded up; prorations rounded half away from zero, once** | The premium is never below the tariff; prorations are neutral for charges and refunds. |
| **A quote whose start date has passed cannot be issued** (re-quote) | Issuing would give retroactive cover. |
| **Review rule in the database, versioned; four-eyes review** | The business changes it at runtime with who/when/why; basic segregation of duties. |
| **D14: endorsements cannot bypass review** | Otherwise R07 is bypassed by quoting low and endorsing high. |
| **RFC 9457 ProblemDetails with a stable `code` and `traceId`**, one global exception handler, no try/catch in controllers | One error format for every error (validation, business, not found, malformed JSON, unknown route, unexpected). The frontend maps `code` to a message from a dictionary; HTTP numbers are never shown. |
| **Injected clock** (`IClock`) | Date rules (expiry, "today", validity) are tested deterministically. |
| **Swagger documentation** of every endpoint with its error codes and examples | The API can be tried without the frontend; a test checks every endpoint is documented. |
| **Angular 22 standalone components with signals, plain CSS**, filters kept in the URL | Small dependency list; the back button and shared links keep the search. |
| **A sober visual design for a daily work tool**: one typeface (IBM Plex Sans, self-hosted, tabular figures), five colours with a meaning each, sentence-case labels, and one emphasised element: the **premium ledger** with a running balance that ends at the net premium | Agents read and compare amounts all day; the ledger shows in one place what the customer was charged and refunded, and why (R05, NFR1). The balance is a display sum of the API's amounts, not a business rule (D13). |

## Options discarded

| Option | Reason |
|---|---|
| Consolidating the backend into 3–4 projects | Fewer projects would be simpler, but the author chose the archetype they know and can defend in depth (D2). |
| Dapper (as in the archetype) | EF Core gives migrations, optimistic concurrency and in-memory SQLite for integration tests with less code. |
| The archetype's JWT authentication and users | Authentication is out of scope; a declared agent name in a header keeps the "who" of NFR1 (A7). |
| The archetype's `Response<T>` wrapper | It hides HTTP status codes and is not a standard; ProblemDetails is built into ASP.NET Core (D9). |
| Review rule in `appsettings.json` | It would have no history of who changed it, when and why (D6). |
| Endorsements "pending review" | New state and workflow, out of the time box; rejecting the increase (D14) closes the gap. |
| "Scheduled cancellation" state | No such status in the statement; the policy is Cancelled immediately and shows the effective date (D11). |
| Issuing with the original dates when the start date has passed, or moving the start to today | Retroactive cover or a silently different term from the one quoted (D5). |
| Banker's or half-up rounding of the annual premium | The author decided the annual premium is always rounded up (D3). |
| Calculating or previewing the premium in the frontend | Two places for the pricing rule is the problem Northgate has today (D13). |
| Taking "today" from the server's or the agent's time zone | Gives a different date from the jurisdiction near midnight (A4). |
| `MAX(number) + 1` for quote/policy numbers | Not safe under concurrency; a sequence table with `UPDATE … RETURNING` is atomic. |
| Global audit log screen and real roles (Agent / Reviewer / Auditor) | Out of scope; traceability is in the data and visible per policy (R05). |
| Angular dev-server proxy | The API already allows the frontend's origin through CORS, so the frontend calls it directly. |
| A UI component library (e.g. Angular Material) | Not needed for 7 screens; keeps the install small. |

## Corrections made to AI output

The AI was useful but not reliable on its own. These are the cases where its output was wrong or incomplete:

| # | What the AI produced | Problem | How it was detected | What was done |
|---|---|---|---|---|
| 1 | The example of the policy detail in the API contract: endorsement movement 201.12, net premium 2,512.47 | Inconsistent with the specification's own rules (correct: 197 days → 201.86, net 2,445.86) | A script recalculated every example in the specification | Fixed before committing the specification |
| 2 | First draft of R07 reviewed quotes only | Loophole: quote low, then endorse high without review | Review of the specification by the author | New decision D14 and AC-03.11 |
| 3 | Claimed that changing a rule in `appsettings.json` requires restarting the API | False: the file is reloaded and `IOptionsMonitor` sees the new value | The author questioned the argument | Argument corrected; the decision (rule in the database) was kept for traceability, not for restarts |
| 4 | Expected values in tests calculated by the AI: endorsement −385.59 and cancellation −385.73 over 92 days; Office 200,000 premium 150.00; cancellation −230.35 | All wrong (correct: −385.36; −381.45 over 91 days; 240.00; −230.37). **The code was right, the tests were wrong** | Tests failed; **before changing anything, the amounts were recalculated independently in Python** to decide which side was wrong | Expected values fixed. Rule followed since: never change code to make a test pass without knowing which one is wrong |
| 5 | Controllers with `[Produces("application/json")]` | **Real NFR2 bug:** malformed JSON returned `application/json` instead of `application/problem+json`, and the message leaked the .NET type `System.Nullable`1[System.DateOnly]` | Integration test on malformed JSON | Attribute removed; friendly messages for unreadable values |
| 6 | Agent name dialog using `(ngSubmit)` on a form without `[formGroup]` | **Real bug:** the event is never emitted, so the "Continue" button did nothing | Frontend test of the app shell | Form bound to a `FormGroup` |
| 7 | Test "does not accept a blank agent name" | **False positive:** it passed because the expected text also appears in the dialog's description | Investigating why a sibling test failed | Assertion narrowed to the field error element |
| 8 | Recording instants shown in UTC in the UI | Contradicted assumption A5 (agent's local time) | Rereading the specification while writing this README | Instants shown in local time; test adjusted |
| 9 | Field-error component built with `computed()` over reactive-form state | In a zoneless Angular app it would not update (form state is not a signal) | Code review before running | Changed to a method evaluated on every change detection |
| 10 | A project reference Application.Main → Domain.Core | Broke the layering (the application must depend on domain interfaces only) | Review of project references | Reference removed |
| 11 | `dotnet add package` without versions | Installed 11.x packages, incompatible with .NET 10 | Restore failed (NU1202) | Versions pinned to 10.0.x |
| 12 | Jurisdiction catalog with two public constructors, registered by type | The DI container cannot choose ("constructors are ambiguous"); then the factory depended on `IConfiguration` being registered | `dotnet ef migrations add` and 9 integration tests failed | Explicit factory using the configuration passed to the registration method |
| 13 | Smaller issues | A missing `using`; tests using `Assert.AreEqual(n, list.Count)` (analyzer warnings); a hard-to-read test | Compiler, analyzer, code review | Fixed; the solution builds with zero warnings |

## How to run the tests

**Prerequisites:** .NET SDK 10.0, Node.js 24 with npm 11 (Angular 22). Nothing else: the database is a SQLite file created on first start.

### Backend tests (unit + integration)

```bash
cd prueba/src/backend
dotnet test Northgate.Policies.sln
```

| Project | Tests | What |
|---|---|---|
| `prueba/tests/Northgate.Policies.Domain.UnitTest` | 83 | Business rules without a database: premium, term, proration, calendar per time zone, review rule, quote and policy behaviour |
| `prueba/tests/Northgate.Policies.Application.IntegrationTest` | 25 | Persistence on in-memory SQLite (including the append-only triggers and concurrency), and HTTP tests of the real pipeline with `WebApplicationFactory` (status codes, ProblemDetails, `X-Agent-Name`, Swagger coverage) |

### Frontend tests (Vitest)

```bash
cd prueba/src/frontend
npm ci
npx ng test --watch=false
```

44 tests: error mapping (code → message, traceId, no HTTP numbers), the `X-Agent-Name` interceptor, status badges, and the screens against a mocked HTTP backend (four-eyes, approve, issue, endorse, cancel with confirmation, field errors under their field, quote form). They live next to the components, as is the Angular convention.

> **Windows note:** run the frontend tests from a terminal whose path starts with an upper-case `C:\`. From a lower-case `c:\` path (as some VS Code terminals open), Vitest fails with "Vitest failed to find the runner". This is a Vite path-casing issue, not a test failure.

### Run the backend and the frontend together (clean checkout)

```bash
git clone https://github.com/ingadtorresa/chubbAssessment.git
cd chubbAssessment
```

**Terminal 1 — API** (http://localhost:5101):

```bash
cd prueba/src/backend/Northgate.Policies.Services.WebApi
dotnet run --launch-profile http
```

On first start it creates `northgate.db`, applies the migrations and seeds the review rule (version 1). Swagger UI: http://localhost:5101/swagger.

**Terminal 2 — frontend** (http://localhost:4200):

```bash
cd prueba/src/frontend
npm ci
npm start
```

Open http://localhost:4200. The [user manual](docs/user-manual.md) explains every screen and task. A short walkthrough:

1. Enter an agent name, e.g. `maria.lopez`.
2. **New quote:** Restaurant, insured value 600,000, start date today, jurisdiction Spain → premium 2,244.00, status *Pending review*.
3. Try to approve it as `maria.lopez`: not offered (four-eyes). Click **Change** in the header, enter `juan.perez`, approve with a comment.
4. **Issue policy** → the policy page opens.
5. **Endorse** the insured value, then **Cancel**: each change adds a premium movement with who, when and why.
6. **Policies:** search by part of the name or number and filter by status. **Review rule:** see the history and create a new version.

To start again from an empty database, stop the API and delete `northgate.db` in the WebApi folder.

## Observations

**Known limits**

- **Identity is declared, not authenticated.** Anyone can type any agent name, so four-eyes review is only as strong as that name. Any agent can change the review rule. Real authentication and roles are out of scope (spec §4).
- **Numbering can have gaps.** The next number is taken from a sequence table in its own statement; if saving fails afterwards (e.g. a concurrency conflict), that number is not reused. Numbers are unique and increasing.
- **SQLite** is fine for one instance and this volume; several API instances would need a server database (the provider can be changed in EF Core).
- **"Today" comes from the server clock** converted to the jurisdiction's time zone; a wrong server clock gives wrong dates.
- **Frontend tests** use a mocked backend; there is no browser end-to-end suite. The full flow was checked manually against the running API.
- **AutoMapper 16** logs a licence warning at startup: it is free for development and testing, which covers this exercise; production use would need a licence or manual mapping.
- `npm ci` prints `install-scripts` warnings for optional native packages of the Angular build tools; they do not affect the build or the tests.
- The UI is in English, like the specification; amounts are shown in EUR.

**With more time**

- Authentication with real roles (Agent, Reviewer, Auditor) and the review rule restricted to an administrator.
- An endorsement flow that goes to review instead of being rejected (D14), and a global audit screen.
- Browser end-to-end tests (Playwright) of the main flows, and a CI pipeline running both test suites.
- Docker Compose to start the API and the frontend with one command; structured logging and health checks.
- Spanish translation of the UI.
