# Financial Projection Platform — Task List

> Last updated: 2026-04-13 (Phase 8 complete — ALL PHASES DONE)  
> See `tasks/plan.md` for full acceptance criteria per task

---

## Phase 0 — Project Setup

- [x] **0.1** Initialize solution structure (API + Web projects, packages, CORS, health endpoint) ✅ 2026-04-13
- [x] **0.2** Database setup — EF Core models, AppDbContext, initial migration ✅ 2026-04-13

### ✅ Checkpoint 0: `dotnet build` ✓ | `npm run dev` ✓ | GET /api/health = 200 ✓

---

## Phase 1 — Authentication

- [x] **1.1** Google OAuth2 + JWT backend (AuthController, TokenService) ✅ 2026-04-13
- [x] **1.2** Auth frontend — LoginPage, AuthCallback, useAuth hook, ProtectedRoute, router ✅ 2026-04-13

### ✅ Checkpoint 1: Google login works end-to-end ✓

---

## Phase 2 — Data Foundation

- [x] **2.1** LineItems API — CRUD + auto-seed default items ✅ 2026-04-13
- [x] **2.2** Data Entry page shell — 4 tabs, year selector, add/delete items ✅ 2026-04-13

### ✅ Checkpoint 2: Navigate tabs → see default items → add/delete ✓

---

## Phase 3 — Data Entry Grid

- [x] **3.1** MonthlyEntries API — GET grid data, PUT cell upsert ✅ 2026-04-13
- [x] **3.2** YearGrid component — spreadsheet UI, inline edit, auto-save, sub-totals ✅ 2026-04-13

### ✅ Checkpoint 3: Enter amounts → summaries correct → persist after reload ✓

---

## Phase 4 — Financial Ratios

- [x] **4.1** FinancialRatioService + Dashboard ratios API ✅ 2026-04-13
- [x] **4.2** Ratio Cards UI component ✅ 2026-04-13

### ✅ Checkpoint 4: Ratio cards show correct values, null → "—" ✓

---

## Phase 5 — Copy to Next Year

- [x] **5.1** Copy-to-year API + CopyToNextYearDialog UI ✅ 2026-04-13

### ✅ Checkpoint 5: Copy structure → next year items appear, amounts = 0 ✓

---

## Phase 6 — Dashboard

- [x] **6.1** Dashboard trend API (year + all-time) ✅ 2026-04-13
- [x] **6.2** Dashboard page — TrendChart, NetWorthChart, year filter, ratio cards ✅ 2026-04-13

### ✅ Checkpoint 6: Dashboard charts correct for both year and all-time filters ✓

---

## Phase 7 — Financial Projection

- [x] **7.1** ProjectionService + Projection API (scenario + goal) ✅ 2026-04-13
- [x] **7.2** Projection page — settings form, scenario chart, goal card ✅ 2026-04-13

### ✅ Checkpoint 7: ProjectionServiceTests (12 tests ✓), scenario chart (Nominal vs Real), goal card ✓

---

## Phase 8 — Tests + Deployment

- [x] **8.1** Unit tests — LineItemSeedTests (16 tests — 22 items, per-tab, sub-category, names, idempotency) ✅ 2026-04-13
- [x] **8.2** IIS deployment config — web.config for SPA (rewrite + HTTPS headers) + API (ASP.NET Core Module v2) ✅ 2026-04-13

### ⬜ Checkpoint 8: E2E verification on production (manual — see plan.md Checkpoint 8 checklist)

---

## Progress

| Phase | Status | Checkpoint |
|-------|--------|------------|
| 0 Setup | ✅ Done | `dotnet build` ✓, migration ✓ |
| 1 Auth | ✅ Done | LoginPage, AuthCallback, JWT, ProtectedRoute ✓ |
| 2 Foundation | ✅ Done | LineItems CRUD + seed, DataEntryPage shell ✓ |
| 3 Grid | ✅ Done | EntriesController, YearGrid, useEntries ✓ |
| 4 Ratios | ✅ Done | RatioService (17 tests ✓), DashboardController, RatioCards UI ✓ |
| 5 Copy | ✅ Done | copy-to-year API (merge/replace), CopyToNextYearDialog ✓ |
| 6 Dashboard | ✅ Done | trend API (year + all-time), DashboardPage, TrendChart, NetWorthChart ✓ |
| 7 Projection | ✅ Done | ProjectionService (12 tests ✓), ProjectionController, ProjectionPage ✓ |
| 8 Tests+Deploy | ✅ Done | LineItemSeedTests (16 tests ✓), IIS web.config SPA + API ✓ — total 45 tests pass |
