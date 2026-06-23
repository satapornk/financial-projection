# Financial Projection Platform - Knowledge Background

This document is the project background for humans and AI agents. It explains the product, domain language, current architecture, and the boundaries that should guide future changes.

When this file conflicts with older planning docs, prefer the current codebase and `AGENTS.md`. `SPEC.md`, `tasks/plan.md`, and `tasks/todo.md` are useful historical design records.

## Product Intent

Financial Projection Platform is a personal finance web app for monthly tracking and future net worth projection.

The app helps an individual user:

- record income, expenses, assets, and debts by month
- see financial health ratios from the latest available data
- inspect yearly and all-time trends
- simulate future net worth under scenario assumptions
- calculate required monthly savings for a financial goal

This is a personal tool, not an accounting system, ERP, or admin dashboard. There is no cross-user reporting, team workflow, or enterprise role model.

## Current State

The product is feature-complete through the original 8 implementation phases.

Implemented areas:

- Google OAuth login with JWT-based frontend session
- per-user line items and monthly entries
- default line item seeding
- month-based data entry workflow
- financial ratio cards
- dashboard trends
- net worth projection and goal calculation
- copy line item structure to another year
- IIS deployment configuration
- backend unit tests for financial formulas and seed behavior

Known test baseline:

- `FinancialRatioServiceTests`: 17 tests
- `ProjectionServiceTests`: 12 tests
- `LineItemSeedTests`: 16 tests
- total: 45 tests

## Technology Snapshot

Backend:

- ASP.NET Core 9 API
- SQL Server
- Entity Framework Core
- ASP.NET Identity user model
- Google OAuth2
- JWT bearer auth
- xUnit tests

Frontend:

- React 19
- TypeScript
- Vite 8
- Tailwind CSS 4
- TanStack Query 5 for server state
- Zustand for auth and locale state
- ApexCharts for charts
- Axios API client

Deployment:

- API hosted on IIS through ASP.NET Core Module v2
- React SPA built with Vite and served as static files
- production API and frontend are separate IIS sites
- HTTPS is required for Google OAuth and financial data protection

## Core Domain Model

The app is organized around four financial tabs:

- `Income`: money coming in
- `Expenses`: money going out
- `Assets`: owned value
- `Debts`: owed value

Line items are the user-defined or system-seeded rows within a tab and year. Monthly entries are the amounts attached to each line item for months 1-12.

Important modeling choices:

- line items are scoped by `UserId`, `Year`, and `Tab`
- monthly entries belong to a line item, not directly to a tab
- custom line items are year-specific
- copying to another year copies line item structure only, not amounts
- projection settings are per user

Default seeded items cover all four tabs. Seeding is idempotent and happens when line items are first requested for a user/year/tab combination.

## Subcategories

Subcategories are used for grouping and financial ratios.

Income:

- `Fixed`
- `Variable`

Expenses:

- `Fixed`
- `Variable`
- `Investment`
- `Saving`

Assets and Debts usually have no subcategory.

In the UI, Income labels are special:

- Income `Fixed` is displayed as active/direct income
- Income `Variable` is displayed as passive/indirect income

Use the existing `subcatKey(subcat, tab)` convention when adding or changing translated labels.

## Key Financial Formulas

Net worth:

```text
Net Worth = Assets - Debts
```

Available cash:

```text
Available Cash = Total Income - Total Expenses
```

Ratios:

```text
Survival Ratio        = Fixed Expenses / Available Cash
Debt-to-Asset         = Debts / Assets
Fixed Expense Ratio   = Fixed Expenses / Assets
Variable Expense Ratio= Variable Expenses / Assets
Investment Ratio      = Investment Expenses / Assets
Savings Ratio         = Saving Expenses / Assets
```

Ratio behavior:

- use the latest month with any data when no explicit month is provided
- if no entries exist, return zeroed ratio data
- when a denominator is zero, the ratio should not crash the app
- frontend displays missing or invalid ratios as an empty dash-like value

Scenario projection:

```text
savings_t = monthly_savings * 12 * (1 + salary_growth_rate)^t
net_worth_t = net_worth_(t-1) * (1 + return_rate) + savings_t - one_time_expense
real_net_worth_t = net_worth_t / (1 + inflation_rate)^t
```

Goal calculation:

```text
PMT = (FV - PV * (1 + r)^n) * r / ((1 + r)^n - 1)
```

Use the existing `ProjectionService` pure calculation methods as the source of truth for exact edge-case behavior.

## Application Workflows

### Authentication

1. Frontend sends the user to `GET /api/v1/auth/google`.
2. Backend completes Google OAuth.
3. Backend creates or updates the `ApplicationUser`.
4. Backend issues a JWT.
5. Frontend stores the JWT through the Zustand auth store.
6. Axios attaches `Authorization: Bearer <token>` automatically.

Every protected API endpoint should derive `userId` from `ClaimTypes.NameIdentifier`. Never accept a user id from the client for data ownership.

### Data Entry

The current data entry experience is month-based.

Layout order:

1. page header
2. month selector
3. ratio cards
4. tabs
5. month content

`MonthSelector` controls cross-year navigation. The old `YearSelector` has been removed.

`MonthView` remains mounted during refresh when existing rows are present. This preserves local expand/collapse state while data reloads.

Notes and amounts are saved together so editing one field does not wipe the other.

### Copy To Year

`POST /api/v1/lineitems/copy-to-year` supports a conflict flow:

- first call with no mode detects conflicts and may return `409`
- second call uses `mode: "merge"` or `mode: "replace"`
- merge adds only missing structure
- replace deletes existing target-year structure and copies all source structure

Amounts are never copied.

### Dashboard

Dashboard trends can be filtered by:

- one year: monthly Jan-Dec trend
- all time: yearly trend for years with data

Trend series should always include:

- Income
- Total Expense
- Assets
- Debts

Dashboard and data entry both use ratio cards.

### Projection

Projection starts from the latest actual net worth derived from user data.

The page combines:

- projection settings form
- scenario chart
- goal result card

Pure calculation logic lives in `ProjectionService`. Keep formulas testable without database dependencies.

## Backend Architecture

Important directories:

- `src/FinancialProjection.API/Controllers`: HTTP endpoints
- `src/FinancialProjection.API/Data`: EF Core context
- `src/FinancialProjection.API/DTOs`: request and response shapes
- `src/FinancialProjection.API/Models`: EF Core entities
- `src/FinancialProjection.API/Services`: business logic and auth token generation

Architectural preferences:

- controllers should stay thin
- services own domain behavior and calculations
- pure financial formulas should remain easy to unit test
- database queries must be scoped to the authenticated user
- keep DTOs explicit instead of leaking EF entities
- validate boundary inputs in controllers or request models

High-value services:

- `FinancialRatioService`
- `ProjectionService`
- `SeedDataService`
- `TokenService`

## Frontend Architecture

Important directories:

- `src/FinancialProjection.Web/src/api`: Axios clients
- `src/FinancialProjection.Web/src/components`: reusable UI pieces
- `src/FinancialProjection.Web/src/hooks`: query and state hooks
- `src/FinancialProjection.Web/src/pages`: route-level views
- `src/FinancialProjection.Web/src/types/index.ts`: shared TypeScript types
- `src/FinancialProjection.Web/src/i18n/translations.ts`: translation keys and dictionaries
- `src/FinancialProjection.Web/src/stores`: Zustand stores

State ownership:

- server state belongs in TanStack Query hooks
- auth state belongs in the Zustand auth store
- locale state belongs in the Zustand locale store
- avoid broad global client state beyond these stores

Styling conventions:

- prefer existing CSS custom property variants
- avoid inline styles where lint rules reject them
- tab colors are driven by `data-tab`
- row dot colors are driven by `data-subcat`
- accessibility attributes such as `aria-selected` and `aria-expanded` should use string values `'true'` and `'false'`

## Internationalization

Translations live in:

```text
src/FinancialProjection.Web/src/i18n/translations.ts
```

Adding a translation key requires updating:

- `TranslationKey` union type
- Thai translation object
- English translation object

TypeScript should fail if one of the required translation entries is missing.

## Invariants And Boundaries

Always preserve:

- data isolation per authenticated user
- no admin or cross-user views
- THB as the single supported currency
- no bank integration or auto-import
- no copy of monthly amounts during year copying
- no storage of Google access tokens in the database
- no sensitive financial amounts in logs
- projection and ratio formulas unless the user explicitly approves a formula change

Ask before changing:

- financial formulas
- tab or subcategory taxonomy
- auth/session storage strategy
- the core data entry workflow
- multi-currency support
- export features
- deployment topology

## Testing Guidance

Use backend tests for business logic and seed behavior.

Common commands:

```bash
dotnet build
dotnet test tests/FinancialProjection.Tests
npm run build --prefix src/FinancialProjection.Web
npm run lint --prefix src/FinancialProjection.Web
```

Risk-based testing guidance:

- formula changes need focused unit tests
- seed changes need seed count and idempotency tests
- data ownership changes need authorization and scoping checks
- frontend workflow changes should be verified in the browser
- deployment config changes should be checked against IIS assumptions

## Useful Local Commands

Run backend:

```bash
dotnet run --project src/FinancialProjection.API
```

Run backend through root npm script:

```bash
npm run backend
```

Run frontend dev server:

```bash
npm run dev --prefix src/FinancialProjection.Web
```

Run frontend build:

```bash
npm run build --prefix src/FinancialProjection.Web
```

Run frontend lint:

```bash
npm run lint --prefix src/FinancialProjection.Web
```

## Documentation Map

Use these files for additional context:

- `AGENTS.md`: current AI working instructions and gotchas
- `README.md`: setup, commands, and endpoint overview
- `docs/adr/`: accepted architecture decision records
- `SPEC.md`: original product specification and acceptance criteria
- `tasks/plan.md`: original implementation plan by phase
- `tasks/todo.md`: completion record for the implementation phases
- `docs/ideas/financial-projection.md`: early product framing and tradeoffs
- `tech-debt.md`: known technical debt, if populated
- `CHANGELOG.md`: historical change log, if maintained

## Suggested Next Improvements

Good follow-up work after this background exists:

- add or update ADRs when important architecture or product decisions change
- convert current technical debt into small, independently testable issues
- add manual E2E verification notes for production deployment
- document frontend UX flows with screenshots once the UI stabilizes
- audit secrets and production config handling before any public deployment
