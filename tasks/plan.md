# Financial Projection Platform — Implementation Plan

> Created: 2026-04-13  
> Based on: SPEC.md v1.1

---

## Dependency Graph

```
Phase 0: Project Setup
    └── Phase 1: Authentication (Google OAuth + JWT)
            └── Phase 2: Data Foundation (DB Schema + LineItems + Seed)
                    └── Phase 3: Data Entry Grid (Core Feature)
                            ├── Phase 4: Financial Ratios
                            ├── Phase 5: Copy to Next Year
                            └── Phase 6: Dashboard
                                        └── Phase 7: Financial Projection
                                                    └── Phase 8: Tests + Deployment
```

**Critical path:** Setup → Auth → Data Foundation → Grid → Dashboard → Projection

---

## Phase 0 — Project Setup

### Task 0.1: Initialize Solution Structure

**Goal:** สร้าง solution ที่ build ได้และ run ได้

**Steps:**
1. สร้าง solution `FinancialProjection.sln`
2. สร้าง ASP.NET Core Web API project: `src/FinancialProjection.API`
3. สร้าง React + Vite + TypeScript project: `src/FinancialProjection.Web`
4. ติดตั้ง NuGet packages: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.AspNetCore.Authentication.Google`, `FluentValidation.AspNetCore`
5. ติดตั้ง npm packages: `react-query`, `axios`, `zustand`, `react-apexcharts apexcharts`, `tailwindcss`, `react-router-dom`
6. ตั้งค่า Vite proxy ให้ forward `/api/*` ไปยัง backend (development)
7. ตั้งค่า CORS ใน ASP.NET Core ให้รับ request จาก frontend origin

**Acceptance Criteria:**
- [ ] `dotnet build` ผ่านโดยไม่มี error
- [ ] `npm run dev` ใน Web project ขึ้น Vite dev server ได้
- [ ] GET `/api/health` (health check endpoint) return 200

**Files to create:**
- `src/FinancialProjection.API/Program.cs`
- `src/FinancialProjection.API/appsettings.json` (connection string, JWT config)
- `src/FinancialProjection.Web/vite.config.ts`
- `src/FinancialProjection.Web/tailwind.config.ts`

---

### Task 0.2: Database Setup + EF Core Models

**Goal:** สร้าง DB schema ทั้งหมดด้วย EF Core migrations

**Steps:**
1. สร้าง Entity classes: `ApplicationUser`, `LineItem`, `MonthlyEntry`, `ProjectionSettings`
2. สร้าง `AppDbContext` พร้อม DbSets และ FluentAPI configuration (indexes, constraints)
3. เพิ่ม connection string ใน `appsettings.json`
4. Run `dotnet ef migrations add InitialSchema` และ `dotnet ef database update`

**Acceptance Criteria:**
- [ ] Migration รัน clean ไม่มี error
- [ ] SQL Server มี 4 tables: `AspNetUsers` (extended), `LineItems`, `MonthlyEntries`, `ProjectionSettings`
- [ ] Foreign key constraints และ indexes ถูกต้องตาม schema ใน SPEC.md

**Files to create:**
- `src/FinancialProjection.API/Models/ApplicationUser.cs`
- `src/FinancialProjection.API/Models/LineItem.cs`
- `src/FinancialProjection.API/Models/MonthlyEntry.cs`
- `src/FinancialProjection.API/Models/ProjectionSettings.cs`
- `src/FinancialProjection.API/Data/AppDbContext.cs`
- `src/FinancialProjection.API/Migrations/` (auto-generated)

---

## ✅ CHECKPOINT 0 — Build Gate
> **Verify before Phase 1:** Solution builds, DB schema created, health endpoint responds

---

## Phase 1 — Authentication

### Task 1.1: Google OAuth2 + JWT Backend

**Goal:** Backend สามารถ authenticate ผ่าน Google และออก JWT ได้

**Steps:**
1. ตั้งค่า Google OAuth credentials ใน Google Console (Client ID, Secret, Redirect URI)
2. เพิ่ม `AddAuthentication().AddGoogle()` และ `AddJwtBearer()` ใน `Program.cs`
3. สร้าง `AuthController`:
   - `GET /api/v1/auth/google` → redirect to Google
   - `GET /api/v1/auth/callback` → รับ Google profile → upsert User ใน DB → generate JWT → redirect frontend พร้อม token
   - `POST /api/v1/auth/logout` → (stateless JWT, clear cookie หรือ instruct client)
   - `GET /api/v1/auth/me` → return current user info จาก JWT claim
4. JWT payload: `{ sub: userId, email, name }`
5. เก็บเฉพาะ `GoogleId`, `Email`, `DisplayName` ใน DB — ไม่เก็บ access token

**Acceptance Criteria:**
- [ ] GET `/api/v1/auth/google` redirect ไป Google consent screen ได้
- [ ] หลัง consent → callback → JWT token ถูก return
- [ ] GET `/api/v1/auth/me` พร้อม valid JWT → return `{ id, email, displayName }`
- [ ] GET `/api/v1/auth/me` โดยไม่มี token → return 401
- [ ] User record ถูกสร้างใน DB เมื่อ login ครั้งแรก, upsert เมื่อ login ซ้ำ

**Files to create:**
- `src/FinancialProjection.API/Controllers/AuthController.cs`
- `src/FinancialProjection.API/Services/TokenService.cs`
- `src/FinancialProjection.API/DTOs/UserDto.cs`

---

### Task 1.2: Auth Frontend — Login Page + Route Guard

**Goal:** Frontend มี Login page และ guard protected routes

**Steps:**
1. สร้าง `LoginPage.tsx` — ปุ่ม "เข้าสู่ระบบด้วย Google" → redirect ไป `/api/v1/auth/google`
2. สร้าง `AuthCallback.tsx` — รับ JWT จาก URL query param → เก็บใน localStorage → redirect ไป `/dashboard`
3. สร้าง `useAuth` hook — อ่าน JWT จาก localStorage, parse claims, expose `{ user, isAuthenticated, logout }`
4. สร้าง `ProtectedRoute` component — ถ้าไม่ได้ login redirect ไป `/login`
5. ตั้งค่า React Router: `/login`, `/callback`, `/` (protected), `/dashboard` (protected), `/entries` (protected), `/projection` (protected)
6. สร้าง `api/client.ts` — Axios instance พร้อม interceptor ใส่ JWT header อัตโนมัติ

**Acceptance Criteria:**
- [ ] เข้า `/dashboard` โดยไม่ login → redirect ไป `/login`
- [ ] คลิก Login with Google → OAuth flow → กลับมาที่ `/dashboard` พร้อม user info
- [ ] Logout → clear token → redirect `/login`
- [ ] Page refresh → ยังคง logged in (token ใน localStorage)

**Files to create:**
- `src/FinancialProjection.Web/src/pages/LoginPage.tsx`
- `src/FinancialProjection.Web/src/pages/AuthCallback.tsx`
- `src/FinancialProjection.Web/src/hooks/useAuth.ts`
- `src/FinancialProjection.Web/src/components/ProtectedRoute.tsx`
- `src/FinancialProjection.Web/src/api/client.ts`
- `src/FinancialProjection.Web/src/App.tsx` (router setup)

---

## ✅ CHECKPOINT 1 — Auth Gate
> **Verify:** Login with real Google account → see protected page → logout works

---

## Phase 2 — Data Foundation

### Task 2.1: LineItems API (CRUD + Seed)

**Goal:** API จัดการ line items และ seed default items สำหรับ user ใหม่

**Steps:**
1. สร้าง `LineItemsController` พร้อม endpoints:
   - `GET /api/v1/lineitems?year={year}&tab={tab}` → list items (userId จาก JWT)
   - `POST /api/v1/lineitems` → create custom item
   - `PUT /api/v1/lineitems/{id}` → rename item (ตรวจ ownership)
   - `DELETE /api/v1/lineitems/{id}` → delete item + cascade MonthlyEntries
2. สร้าง `SeedDataService` — เมื่อ GET lineitems แล้วไม่มี items สำหรับ year นั้น → auto-seed default items (ตาม SPEC.md Section 11)
3. Validation: name ต้องไม่ว่าง, tab ต้องเป็น enum ที่ถูกต้อง, year ต้องเป็น 4 หลัก

**Acceptance Criteria:**
- [ ] GET lineitems ปีใหม่ (ไม่มีข้อมูล) → return default items พร้อม sub-categories ถูกต้อง
- [ ] POST lineitems → item ปรากฏใน list
- [ ] DELETE lineitems/{id} ของ user อื่น → return 403
- [ ] DELETE lineitems/{id} → MonthlyEntries ที่เกี่ยวข้องถูกลบด้วย (cascade)

**Files to create:**
- `src/FinancialProjection.API/Controllers/LineItemsController.cs`
- `src/FinancialProjection.API/Services/SeedDataService.cs`
- `src/FinancialProjection.API/DTOs/LineItemDto.cs`
- `src/FinancialProjection.API/DTOs/CreateLineItemRequest.cs`

---

### Task 2.2: Data Entry Page Shell (Navigation + Year Selector)

**Goal:** Frontend มีหน้า Data Entry พร้อม 4 tabs และ year selector ทำงานได้

**Steps:**
1. สร้าง `DataEntryPage.tsx` — layout พร้อม 4 tabs (Income, Expenses, Assets, Debts)
2. สร้าง `YearSelector` component — dropdown เลือกปี (default = current year), เก็บใน URL query param `?year=2025`
3. สร้าง `useLineItems(year, tab)` hook — fetch line items จาก API เมื่อ year หรือ tab เปลี่ยน
4. แสดง list ของ line items แบบ simple list ก่อน (grid จะทำใน Phase 3)
5. ปุ่ม "+ เพิ่มรายการ" → input dialog → POST lineitems
6. ปุ่ม delete ต่อแต่ละรายการ → confirmation → DELETE lineitems/{id}

**Acceptance Criteria:**
- [ ] เปลี่ยน tab → fetch items ของ tab นั้น
- [ ] เปลี่ยนปี → fetch items ของปีนั้น
- [ ] เพิ่มรายการใหม่ → ปรากฏใน list
- [ ] ลบรายการ → หายจาก list

**Files to create:**
- `src/FinancialProjection.Web/src/pages/DataEntryPage.tsx`
- `src/FinancialProjection.Web/src/components/YearSelector.tsx`
- `src/FinancialProjection.Web/src/hooks/useLineItems.ts`
- `src/FinancialProjection.Web/src/api/lineItems.ts`
- `src/FinancialProjection.Web/src/types/index.ts`

---

## ✅ CHECKPOINT 2 — Data Foundation Gate
> **Verify:** Login → navigate to Data Entry → see default items per tab → add/delete items

---

## Phase 3 — Data Entry Grid (Core Feature)

### Task 3.1: MonthlyEntries API

**Goal:** API อ่านและบันทึกยอดเงินรายเดือน

**Steps:**
1. สร้าง `EntriesController` พร้อม endpoints:
   - `GET /api/v1/entries?year={year}&tab={tab}` → return grid data: `{ lineItemId, name, subCategory, entries: [{month, amount}] }`
   - `PUT /api/v1/entries/{lineItemId}/{month}` → upsert amount (ตรวจ ownership ผ่าน lineItem.UserId)
2. Response format ต้องรองรับ sub-category grouping เพื่อให้ frontend render ได้ง่าย
3. ห้ามรับ userId จาก request body — ใช้ JWT claim เท่านั้น

**Acceptance Criteria:**
- [ ] GET entries → return ทุก line items พร้อม 12 months (amount = 0 ถ้ายังไม่กรอก)
- [ ] PUT entries/{id}/{month} body `{ amount: 1500.50 }` → saved → GET entries return ค่าใหม่
- [ ] PUT entries/{id}/{month} ที่ lineItem เป็นของ user อื่น → 403

**Files to create:**
- `src/FinancialProjection.API/Controllers/EntriesController.cs`
- `src/FinancialProjection.API/DTOs/GridDataDto.cs`
- `src/FinancialProjection.API/DTOs/UpsertEntryRequest.cs`

---

### Task 3.2: YearGrid Component (Spreadsheet UI)

**Goal:** Grid แบบ spreadsheet — rows = items, columns = Jan–Dec + Total — inline editable

**Steps:**
1. สร้าง `YearGrid` component — table ที่มี sticky first column (item name) และ scrollable columns (months)
2. Group rows ตาม SubCategory พร้อม sub-header rows (Fixed, Variable, ฯลฯ)
3. แต่ละ cell เป็น `<input type="number">` — on focus เลือก text ทั้งหมด, on blur → save
4. สร้าง `useEntries(year, tab)` hook — fetch grid data, expose `updateEntry(lineItemId, month, amount)`
5. Auto-save: on blur → call `PUT /entries/{id}/{month}` → show subtle save indicator
6. แสดง "Total" column — sum ทุก month ของแต่ละ row (คำนวณ client-side)
7. แสดง sub-total rows (per sub-category) และ grand total row — bold, non-editable
8. Loading skeleton ขณะ fetch

**Acceptance Criteria:**
- [ ] Grid แสดงถูกต้อง: rows grouped by sub-category, 12 month columns + Total column
- [ ] แก้ไข cell → blur → บันทึก → reload page → ค่าเดิมยังอยู่
- [ ] Sub-total และ grand total อัปเดต real-time เมื่อกรอกข้อมูล
- [ ] Total column = sum ของ Jan–Dec สำหรับแต่ละ row
- [ ] ตัวเลข format เป็น Thai currency (ทศนิยม 2 ตำแหน่ง)

**Files to create:**
- `src/FinancialProjection.Web/src/components/YearGrid/YearGrid.tsx`
- `src/FinancialProjection.Web/src/components/YearGrid/GridCell.tsx`
- `src/FinancialProjection.Web/src/components/YearGrid/SubTotalRow.tsx`
- `src/FinancialProjection.Web/src/hooks/useEntries.ts`
- `src/FinancialProjection.Web/src/api/entries.ts`
- `src/FinancialProjection.Web/src/utils/formatCurrency.ts`

---

## ✅ CHECKPOINT 3 — Core Data Entry Gate
> **Verify:** กรอกข้อมูล Jan–Dec ทุก tab → sub-totals และ grand totals ถูกต้อง → reload → ข้อมูลยังอยู่

---

## Phase 4 — Financial Ratios

### Task 4.1: FinancialRatioService + API

**Goal:** คำนวณ 7 ratios จากข้อมูลล่าสุด

**Steps:**
1. สร้าง `FinancialRatioService` — รับ `(userId, year, month)` → query DB → คำนวณ 7 ratios
   - ดึง totals จาก MonthlyEntries grouped by tab/subCategory สำหรับ month ที่ระบุ
   - คำนวณแต่ละ ratio ตาม formula ใน SPEC.md
   - ถ้า denominator = 0 → return `null` สำหรับ ratio นั้น
2. สร้าง `DashboardController`:
   - `GET /api/v1/dashboard/ratios?year={year}&month={month}` → return 7 ratios
   - ถ้าไม่ระบุ month → ใช้เดือนล่าสุดที่มีข้อมูล (มี entry amount > 0)

**Acceptance Criteria:**
- [ ] Ratios คำนวณถูกต้องด้วย known test data (เขียน unit test ใน `FinancialRatioServiceTests`)
- [ ] denominator = 0 → ratio = null (ไม่ throw exception)
- [ ] ไม่มีข้อมูลเลย → ratios ทั้งหมด = null

**Files to create:**
- `src/FinancialProjection.API/Services/FinancialRatioService.cs`
- `src/FinancialProjection.API/Controllers/DashboardController.cs` (initial)
- `src/FinancialProjection.API/DTOs/RatiosDto.cs`
- `tests/FinancialProjection.Tests/FinancialRatioServiceTests.cs`

---

### Task 4.2: Ratio Cards UI

**Goal:** แสดง 7 ratio cards ใน Data Entry page (sidebar หรือ panel ด้านบน)

**Steps:**
1. สร้าง `RatioCards` component — grid ของ cards แสดง name + value ของแต่ละ ratio
2. สร้าง `useRatios(year, month)` hook
3. แสดง `"—"` เมื่อ value = null
4. Color coding: Net Worth (สีเขียวถ้า > 0, แดงถ้า < 0), ratios อื่นๆ neutral

**Acceptance Criteria:**
- [ ] Ratio cards แสดงค่าที่ถูกต้องหลังกรอกข้อมูล (refresh หน้า)
- [ ] null ratio แสดงเป็น "—" ไม่ crash
- [ ] Net Worth สีถูกต้องตาม sign

**Files to create:**
- `src/FinancialProjection.Web/src/components/RatioCards/RatioCards.tsx`
- `src/FinancialProjection.Web/src/components/RatioCards/RatioCard.tsx`
- `src/FinancialProjection.Web/src/hooks/useRatios.ts`
- `src/FinancialProjection.Web/src/api/dashboard.ts`

---

## ✅ CHECKPOINT 4 — Ratios Gate
> **Verify:** กรอกข้อมูล → ratio cards แสดงค่าถูกต้อง → ลองให้ Assets = 0 → ratio แสดง "—" ไม่ crash

---

## Phase 5 — Copy to Next Year

### Task 5.1: Copy-to-Year API + UI

**Goal:** Copy line item structure ไปปีถัดไป โดยไม่ copy amounts

**Steps:**
1. เพิ่ม endpoint `POST /api/v1/lineitems/copy-to-year` body `{ fromYear, toYear }`
   - ตรวจสอบ ownership (userId จาก JWT)
   - Query line items ของ fromYear
   - Insert copies ไป toYear พร้อม SortOrder เดิม, SubCategory เดิม, Name เดิม
   - ไม่ copy MonthlyEntries — amounts เริ่มต้นเป็น 0 (MonthlyEntries จะถูกสร้างเมื่อ PUT entries)
   - ถ้า toYear มี items อยู่แล้ว → return list ของ conflicts และ require `{ mode: 'merge' | 'replace' }` param
2. สร้าง `CopyToNextYearDialog` component — confirmation dialog พร้อม warning ถ้ามี conflict
3. เพิ่มปุ่ม "Copy to [Year+1]" ใน DataEntryPage (แสดงเมื่อเลือกปีที่มีข้อมูล)

**Acceptance Criteria:**
- [ ] Copy ปีที่มีข้อมูล → ปีถัดไปมี line items เหมือนกัน ทุก amount = 0
- [ ] Copy ไปปีที่มี items อยู่แล้ว → แสดง dialog ให้เลือก merge/replace
- [ ] Replace mode → ลบ items เดิมทั้งหมดใน toYear แล้ว copy ใหม่
- [ ] Merge mode → เพิ่มเฉพาะ items ที่ยังไม่มีใน toYear (by name + subCategory)

**Files to create:**
- เพิ่มใน `LineItemsController.cs`
- `src/FinancialProjection.Web/src/components/CopyToNextYearDialog.tsx`

---

## ✅ CHECKPOINT 5 — Copy Gate
> **Verify:** Copy ปี 2025 ไป 2026 → เปิดปี 2026 เห็น items เดิม amounts ว่างทั้งหมด

---

## Phase 6 — Dashboard

### Task 6.1: Dashboard Trend API

**Goal:** API ส่ง data สำหรับ trend charts

**Steps:**
1. เพิ่มใน `DashboardController`:
   - `GET /api/v1/dashboard/trend?year={year}` → monthly totals (Jan–Dec) แบ่งตาม category: Income, Total Expense, Assets, Debts
   - `GET /api/v1/dashboard/trend/all` → yearly totals per year (เฉพาะปีที่มี entry > 0 อย่างน้อย 1 รายการ)
2. Response: `{ labels: ['Jan', 'Feb', ...], series: [{ name: 'Income', data: [1000, 1200, ...] }] }`

**Acceptance Criteria:**
- [ ] Year trend: data points ครบ 12 เดือน (0 สำหรับเดือนที่ไม่มีข้อมูล)
- [ ] All-time trend: ไม่รวมปีที่ไม่มีข้อมูลเลย
- [ ] Series 4 ตัว: Income, Total Expense, Assets, Debts ครบเสมอ

---

### Task 6.2: Dashboard Page UI

**Goal:** Dashboard page พร้อม charts และ ratio cards

**Steps:**
1. สร้าง `DashboardPage.tsx` layout:
   - Year filter dropdown (options: ทุกปีที่มีข้อมูล + "All")
   - Row 1: Ratio cards (7 cards)
   - Row 2: Main trend chart (line chart, 4 series)
   - Row 3: Net Worth progression chart
2. สร้าง `TrendChart` component — ApexCharts line chart รับ `{ labels, series }` prop
3. สร้าง `useDashboardTrend(year | 'all')` hook
4. เมื่อ filter = year → monthly labels (Jan–Dec)
5. เมื่อ filter = 'all' → yearly labels (2023, 2024, 2025, ...)

**Acceptance Criteria:**
- [ ] เลือกปี → chart แสดง 12 data points (months)
- [ ] เลือก All → chart แสดง data points รายปี (ไม่มีปีที่ว่างเปล่า)
- [ ] Ratio cards แสดงข้อมูลล่าสุด (เดือนล่าสุดของปีที่เลือก)
- [ ] Net Worth chart แสดง progression ถูกต้อง

**Files to create:**
- `src/FinancialProjection.Web/src/pages/DashboardPage.tsx`
- `src/FinancialProjection.Web/src/components/Charts/TrendChart.tsx`
- `src/FinancialProjection.Web/src/components/Charts/NetWorthChart.tsx`
- `src/FinancialProjection.Web/src/hooks/useDashboardTrend.ts`

---

## ✅ CHECKPOINT 6 — Dashboard Gate
> **Verify:** Dashboard แสดง trend ถูกต้อง เมื่อ filter เปลี่ยน chart อัปเดต — All filter ไม่แสดงปีว่าง

---

## Phase 7 — Financial Projection

### Task 7.1: ProjectionService + API

**Goal:** Backend คำนวณ projection scenarios และ goal-based

**Steps:**
1. สร้าง `ProjectionService`:
   - `CalculateScenario(settings, currentNetWorth)` → return `[{ year, projectedNetWorth, realNetWorth }]` สูงสุด 10 ปี
   - `CalculateGoal(settings, currentNetWorth)` → return `{ requiredMonthlySavings }` หรือ null ถ้าคำนวณไม่ได้
   - ใช้ formula ตาม SPEC.md Section 3.6
2. สร้าง `ProjectionController`:
   - `GET /api/v1/projection/settings` → return saved settings
   - `PUT /api/v1/projection/settings` → save settings (upsert)
   - `GET /api/v1/projection/scenario` → ดึง current net worth จาก DB → run scenario → return chart data
   - `GET /api/v1/projection/goal` → return required monthly savings

**Acceptance Criteria:**
- [ ] Scenario calculation: ตรวจด้วย manual calculation ตาม formula ใน SPEC.md (unit test)
- [ ] Goal calculation: PMT formula ถูกต้อง
- [ ] ถ้า r = 0 (return rate = 0) → handle division ด้วยสูตร linear แทน (edge case)
- [ ] Starting net worth ดึงจากเดือนล่าสุดที่มีข้อมูล อัตโนมัติ

**Files to create:**
- `src/FinancialProjection.API/Services/ProjectionService.cs`
- `src/FinancialProjection.API/Controllers/ProjectionController.cs`
- `src/FinancialProjection.API/DTOs/ProjectionDto.cs`
- `tests/FinancialProjection.Tests/ProjectionServiceTests.cs`

---

### Task 7.2: Projection Page UI

**Goal:** หน้า Projection พร้อม dual view (Scenario + Goal)

**Steps:**
1. สร้าง `ProjectionPage.tsx` — แบ่งเป็น 2 ส่วน:
   - **ส่วนบน: Projection Settings Form** — fields ทุกตัวตาม SPEC.md P2 + P4
   - **ส่วนกลาง: Scenario Chart** — line chart 2 series (Nominal + Real/inflation-adjusted)
   - **ส่วนล่าง: Goal Card** — แสดง "ต้องออม X บาท/เดือน" เพื่อบรรลุเป้าหมาย
2. สร้าง `ProjectionForm` component — ทุก field พร้อม validation (ค่าต้องเป็น positive number)
3. Starting Net Worth แสดงเป็น read-only — ดึงจาก API (ข้อมูลล่าสุด)
4. เมื่อกด "คำนวณ" → save settings → fetch scenario + goal → update charts

**Acceptance Criteria:**
- [ ] Form validation: ค่าลบไม่ได้, Projection Years 1–10
- [ ] Chart แสดง 2 series: nominal และ real (inflation-adjusted)
- [ ] Goal card แสดง required monthly savings ถูกต้อง
- [ ] Starting Net Worth = ค่าจาก actual data ล่าสุด (read-only)
- [ ] Settings persist เมื่อ reload page

**Files to create:**
- `src/FinancialProjection.Web/src/pages/ProjectionPage.tsx`
- `src/FinancialProjection.Web/src/components/ProjectionForm/ProjectionForm.tsx`
- `src/FinancialProjection.Web/src/components/ProjectionForm/GoalCard.tsx`
- `src/FinancialProjection.Web/src/hooks/useProjection.ts`
- `src/FinancialProjection.Web/src/api/projection.ts`

---

## ✅ CHECKPOINT 7 — Projection Gate
> **Verify:** ใส่ assumptions → คำนวณ → chart แสดง net worth growth 10 ปี → Goal card แสดง required savings

---

## Phase 8 — Tests + Deployment

### Task 8.1: Unit Tests (Backend)

**Goal:** ครอบคลุม business logic ทั้งหมดด้วย tests

**Steps:**
1. `FinancialRatioServiceTests` — ทดสอบทุก ratio: normal case, denominator = 0, all zeros
2. `ProjectionServiceTests` — ทดสอบ: normal scenario, r = 0 edge case, goal calculation
3. `LineItemSeedTests` — ทดสอบว่า seed data ครบตาม SPEC.md Section 11

**Acceptance Criteria:**
- [ ] `dotnet test` ผ่าน 100%
- [ ] ทุก ratio มี test case สำหรับ denominator = 0

**Files to create:**
- `tests/FinancialProjection.Tests/FinancialRatioServiceTests.cs`
- `tests/FinancialProjection.Tests/ProjectionServiceTests.cs`

---

### Task 8.2: IIS Deployment Configuration

**Goal:** Deploy ได้บน Windows Server + IIS

**Steps:**
1. Publish React frontend: `npm run build` → static files ใน `dist/`
2. ตั้งค่า `web.config` สำหรับ IIS เพื่อ serve SPA (rewrite rules สำหรับ React Router)
3. Publish ASP.NET Core API: `dotnet publish -c Release`
4. ตั้งค่า IIS Application Pool (No Managed Code สำหรับ ASP.NET Core)
5. ตั้งค่า HTTPS binding + SSL certificate
6. ตั้งค่า environment variables ผ่าน IIS Manager (connection string, JWT secret, Google credentials)

**Files to create:**
- `src/FinancialProjection.Web/public/web.config` (IIS SPA rewrite rules)
- `src/FinancialProjection.API/web.config` (ASP.NET Core Module config)

**Acceptance Criteria:**
- [ ] Production build ใช้งานได้บน IIS
- [ ] Google OAuth callback URL ตรงกับ production domain
- [ ] HTTPS บังคับ (HTTP redirect ไป HTTPS)

---

## ✅ CHECKPOINT 8 — Final Gate (E2E Verification)

ทดสอบทุกข้อใน SPEC.md Section 9:

- [ ] Auth: Google login → redirect → user ใน DB
- [ ] Data entry: กรอก Jan–Dec → summary ถูกต้อง
- [ ] Custom items: scoped ต่อ user + year
- [ ] Ratios: ค่าถูกต้อง, denominator 0 → "—"
- [ ] Copy to next year: amounts ว่าง, items ครบ
- [ ] Dashboard year filter: 12-month trend
- [ ] Dashboard all-time: ไม่มีปีว่าง
- [ ] Projection: chart + goal card ถูกต้อง
- [ ] Data isolation: user B ไม่เห็นข้อมูล user A

---

## Summary

| Phase | งาน | Vertical Slice |
|-------|-----|----------------|
| 0 | Project Setup + DB Schema | Build + DB ใช้งานได้ |
| 1 | Auth | Login → Protected Page |
| 2 | LineItems Foundation | Navigate → See Items |
| 3 | Data Entry Grid | Enter Amounts → Saved |
| 4 | Financial Ratios | See Live Ratios |
| 5 | Copy to Next Year | Copy Structure |
| 6 | Dashboard | See Trends |
| 7 | Projection | Calculate Future |
| 8 | Tests + Deploy | Production Ready |
