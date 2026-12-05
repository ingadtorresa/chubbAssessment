# Northgate Cover — frontend

Angular 22 single-page application for the agents (quotes, reviews, policies, endorsements, cancellations).
It talks to the Web API at `http://localhost:5101/api` (see `src/app/core/api/api-base-url.ts`).

```bash
npm ci          # install the exact versions from package-lock.json
npm start       # http://localhost:4200 (the API must be running)
npm test        # unit tests (Vitest), single run: npx ng test --watch=false
npm run build   # production build in dist/
```

Structure:

| Folder | Content |
|---|---|
| `src/app/core` | API client and models, agent identity (`X-Agent-Name`), error mapping (code → message) |
| `src/app/shared` | Status badge with tooltip, error banner, field errors, pager, helpers |
| `src/app/features` | One folder per area: `policies`, `quotes`, `review-rule` |
| `src/testing` | Test data builders |

The screens and the error codes come from `prueba/especificacion/api-contract.md`.
