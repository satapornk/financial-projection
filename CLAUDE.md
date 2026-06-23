# CLAUDE.md — Financial Projection Platform

AI assistant instructions for this project.

## Project Summary

Personal financial web app: monthly income/expense/asset/debt tracking + financial ratio cards + trend dashboard + net worth projection (scenario & goal-based).

**Stack:** ASP.NET Core 9 API · SQL Server + EF Core · Google OAuth2 + JWT · React 19 + TypeScript + Vite 8 · Tailwind CSS 4 · TanStack Query 5 · Zustand · ApexCharts · xUnit

**Status:** Feature-complete (all 8 phases done). 45 unit tests pass.

## Key Commands

```bash
# Backend
dotnet build                          # from repo root or src/FinancialProjection.API
dotnet run --project src/FinancialProjection.API
dotnet test tests/FinancialProjection.Tests

# EF Core migrations
dotnet ef migrations add <Name> --project src/FinancialProjection.API
dotnet ef database update --project src/FinancialProjection.API

# Frontend
cd src/FinancialProjection.Web
npm run dev       # dev server on :5173
npm run build     # tsc + vite build → dist/
npm run lint
```

## Project Structure

```
src/FinancialProjection.API/
  Controllers/   — AuthController, LineItemsController, EntriesController,
                   DashboardController, ProjectionController
  Data/          — AppDbContext
  DTOs/          — request/response shapes (CopyToYearRequest, GridDataDto, RatiosDto,
                   TrendDto, ProjectionDto, UpsertEntryRequest, etc.)
  Models/        — ApplicationUser (extends IdentityUser), LineItem, MonthlyEntry,
                   ProjectionSettings
  Services/      — FinancialRatioService (static Calculate + async GetRatiosAsync)
                   ProjectionService (static CalculateScenario/CalculateGoalPmt + async)
                   SeedDataService (22 default line items across 4 tabs)
                   TokenService (JWT generation)
  Program.cs     — DI wiring: DbContext, CORS, JWT+Google auth, services

src/FinancialProjection.Web/src/
  api/           — client.ts (Axios instance), entries.ts, lineItems.ts,
                   dashboard.ts, projection.ts
  components/    — YearGrid/{GridCell,SubTotalRow,YearGrid}
                   RatioCards/{RatioCard,RatioCards}
                   Charts/{TrendChart,NetWorthChart}
                   ProjectionForm/{ProjectionForm,GoalCard}
                   Layout/{Layout}, CopyToNextYearDialog, ProtectedRoute
                   MonthView/{MonthView,MonthItemRow}, MonthSelector, YearTrendChart,
                   LangToggle
  hooks/         — useAuth, useEntries, useLineItems, useRatios,
                   useDashboardTrend, useProjection
  pages/         — LoginPage, AuthCallback, DataEntryPage, DashboardPage, ProjectionPage
  types/index.ts — all shared TypeScript types

tests/FinancialProjection.Tests/
  FinancialRatioServiceTests.cs   — 17 tests
  ProjectionServiceTests.cs       — 12 tests
  LineItemSeedTests.cs            — 16 tests (EF Core InMemory)
```

## Architecture Patterns

### Auth flow
1. Frontend redirects to `GET /api/v1/auth/google`
2. Backend completes OAuth → creates/updates `ApplicationUser` → issues JWT
3. JWT stored in `localStorage` via Zustand (`useAuth` store)
4. Axios client (`api/client.ts`) attaches `Authorization: Bearer <token>` header automatically

### Data scoping
Every API endpoint extracts `userId` from `User.FindFirst(ClaimTypes.NameIdentifier)` — data is always scoped per user. No admin routes.

### Line items & seeding
`SeedDataService.SeedDefaultItemsAsync(userId, year, tab)` is called on first GET for a tab/year combo. Creates 22 default items (4 tabs, sub-categories). Idempotent — checks `IsDefault` flag.

### Financial calculations
`FinancialRatioService.Calculate(ratios)` is pure static — inputs are tab totals. `ProjectionService.CalculateScenario` and `CalculateGoalPmt` are also pure static — easy to test without DB.

### Copy-to-year
`POST /api/v1/lineitems/copy-to-year` with `mode`: null (returns 409 with conflict info), `"merge"` (add only new), `"replace"` (delete existing then copy all).

### Frontend state
- **Server state:** TanStack Query (`useEntries`, `useLineItems`, etc.)
- **Auth state:** Zustand (`useAuth`)
- **No global client state** beyond auth

### i18n
- `src/i18n/translations.ts` — `TranslationKey` union type + `th`/`en` translation objects
- `src/stores/useLocale.ts` — Zustand store; `const { t } = useLocale()` in components
- Adding a key: update union type + `th` object + `en` object (all 3 or TypeScript errors)
- Income subcategory labels differ from other tabs: Fixed→Active/ทางตรง, Variable→Passive/ทางอ้อม
- Use `subcatKey(subcat, tab)` helper (duplicated in MonthView, YearTrendChart, DataEntryPage)

### CSS theming pattern
- Component variants use CSS custom properties: `.ratio-card--green { --rc-bg: #edfbf6; --rc-val: #0d9488; }`
- Tab active colors use attribute selectors: `.tab-btn[data-tab="Income"].active { --tab-active-bg: #edfbf6; }`
- Tab buttons have `data-tab={tab}` in JSX to enable this CSS targeting

## Configuration

`appsettings.json` keys that must be set for production:
- `ConnectionStrings:DefaultConnection`
- `Jwt:Key` (32+ chars, random)
- `Authentication:Google:ClientId` + `ClientSecret`
- `Cors:AllowedOrigins` (production frontend URL)

Never commit real secrets — use `appsettings.Production.json` (gitignored) or environment variables.

## Testing Notes

- Tests use `xUnit` + EF Core InMemory (`Microsoft.EntityFrameworkCore.InMemory`)
- `FinancialRatioServiceTests` and `ProjectionServiceTests` test pure static methods — no DB needed
- `LineItemSeedTests` uses InMemory DB to verify seeding behavior
- Test project references API project via `<ProjectReference>`

## IIS Deployment

- `src/FinancialProjection.Web/public/web.config` — SPA URL rewrite, HTTPS redirect, security headers
- `src/FinancialProjection.API/web.config` — ASP.NET Core Module v2, HTTP→HTTPS redirect
- Build: `dotnet publish -c Release` for API; `npm run build` → `dist/` for frontend

## Gotchas

- Vite proxy (`vite.config.ts`) only applies in dev. Production SPA is served by IIS; API is a separate IIS site.
- `SeedDataService` runs inside a request — it uses the scoped `AppDbContext`, not a singleton.
- `FinancialRatioService.GetRatiosAsync` queries the latest month with any data; if no entries exist it returns zeroed ratios (not an error).
- `CopyToNextYearDialog` has a 3-step flow: confirm → conflict (if mode=null returns 409) → done/error. The `mode` is only sent on the second call.
- ApexCharts needs `window` — SSR would break it; this is a pure-client SPA so no issue.
- `aria-selected` / `aria-expanded` must use string `'true'/'false'` not boolean — linter (jsx-a11y) rejects dynamic boolean expressions on aria attributes.
- `DataEntryPage` is month-based (not year grid): MonthSelector navigates months (and years — cross-year navigation built in), MonthView shows items for selected month.
- `YearSelector` component was removed — year is now controlled entirely through MonthSelector cross-year navigation.
- `CopyToNextYearDialog` trigger moved to `.copy-year-btn` icon button in the page-header (right side), not a standalone toolbar button.
- `DataEntryPage` layout order: page-header → MonthSelector → RatioCards → Tabs → MonthView content.
- `MonthView` groups support expand/collapse — click group header to toggle; collapsed state is local (`useState<Set<string>>`). Chevron rotates on collapse.
- `DataEntryPage` keeps `MonthView` mounted during `refresh()` by checking `rows.length > 0` — unmounting on every load would reset MonthView's local collapse state. Skeleton only shows on initial load (rows empty).
- `MonthItemRow` is wrapped in `.month-item-wrap` div; `border-bottom` lives on the wrap, not the row — allows note input row to sit inside the same visual block.
- Dot colors in `MonthItemRow` use `data-subcat={subCategory ?? 'other'}` attribute + CSS attribute selectors (not inline styles — linter rejects inline styles).
- Note and amount are always sent together in `onUpdate` — saving amount passes `entry?.note`, saving note passes `entry?.amount ?? 0`. Neither field accidentally wipes the other.
- `MonthItemRow` uses `amountFocusedRef` and `noteFocusedRef` (not state) to prevent `useEffect` from resetting display values while the user is actively typing.
- `updateLineItem` API (was `renameLineItem`) accepts `name` + `subCategory` — use it for both rename and subcategory moves. Backend `RenameLineItemRequest` DTO was extended accordingly.
