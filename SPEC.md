# Financial Projection Platform — SPEC.md

> Version: 1.1  
> Date: 2026-04-13  
> Status: Approved

---

## 1. Objective

สร้าง Personal Financial Projection Web Platform (SaaS) สำหรับคนทั่วไป ที่ช่วยให้ผู้ใช้:
- บันทึกรายรับ รายจ่าย สินทรัพย์ และหนี้สิน รายเดือน
- เห็น Financial Health ผ่าน Ratios อัตโนมัติ
- ดู Trend Dashboard รายปีและทุกปี
- Simulate อนาคตทางการเงินแบบ Scenario และ Goal-based

**Success criteria:** User สามารถกรอกข้อมูลทั้งปี ดู summary + ratios ได้ถูกต้อง และ project net worth 10 ปีข้างหน้าได้

---

## 2. Target Users

- คนทั่วไปที่ต้องการ track การเงินส่วนตัวอย่างเป็นระบบ
- ผู้ที่เคยใช้ Excel บันทึกการเงิน และต้องการ tool ที่ดีกว่า
- **ไม่ใช่** นักบัญชี หรือ enterprise (ไม่มี admin/multi-tenant management)

---

## 3. Core Features & Acceptance Criteria

### 3.1 Authentication

| # | Feature | Acceptance Criteria |
|---|---------|---------------------|
| A1 | Google OAuth2 Login | User คลิก "Login with Google" → OAuth flow → redirect กลับ app พร้อม JWT token |
| A2 | Session persistence | JWT stored ใน httpOnly cookie หรือ localStorage, refresh token ต่ออายุ session |
| A3 | Data isolation | User ดูได้เฉพาะข้อมูลของตัวเอง — ทุก API endpoint ต้อง verify userId จาก token |
| A4 | Logout | Clear token, redirect ไป login page |

### 3.2 Data Entry — Year Grid

| # | Feature | Acceptance Criteria |
|---|---------|---------------------|
| D1 | 4-Tab layout | Tabs: Income, Expenses, Assets, Debts |
| D2 | Year selector | เลือกปีที่ต้องการดู/กรอก (default = current year) |
| D3 | Year-grid view | Rows = line items, Columns = Jan–Dec + Total. ทุก cell editable inline |
| D4 | Sub-category grouping | Income: Fixed/Variable; Expenses: Fixed/Variable/Investment/Saving; Assets/Debts: flat |
| D5 | Custom line items | เพิ่ม/ลบรายการเองได้, scoped ต่อ userId + year ของแต่ละ tab |
| D6 | Summary rows | Sub-total ต่อ sub-category + Grand total ต่อ tab — คำนวณ real-time |
| D7 | Horizontal totals | Column "Total" = sum ทั้ง 12 เดือน ต่อ row |
| D8 | Auto-save | บันทึกอัตโนมัติเมื่อ user ออกจาก cell (on blur) หรือ debounced 1 วินาที |

### 3.3 Financial Ratios

คำนวณจากยอดรวม **เดือนล่าสุดที่มีข้อมูล** และแสดงใน Dashboard / Ratio panel

| Ratio | Formula |
|-------|---------|
| Net Worth | Assets − Debts |
| Survival Ratio | Fixed Expenses / Available Cash |
| Debt-to-Asset | Debts / Assets |
| Fixed Expense Ratio | Fixed Expense / Assets |
| Variable Expense Ratio | Variable Expense / Assets |
| Investment Ratio | Investment / Assets |
| Savings Ratio | Savings / Assets |

> **Available Cash** = Total Income − Total Expenses (ทุก expenses รวมกัน)

Acceptance criteria:
- ถ้า denominator = 0 ให้ return `null` (แสดงเป็น "—" ใน UI ไม่ crash)
- แสดงทศนิยม 2 ตำแหน่ง เช่น 0.35 หรือ 35%

### 3.4 Dashboard

| # | Feature | Acceptance Criteria |
|---|---------|---------------------|
| DB1 | Year filter | Dropdown เลือกปี → แสดง line chart trend 12 เดือน (Jan–Dec) |
| DB2 | All-time filter | เลือก "All" → แสดง line chart trend รายปี (ทุกปีที่มีข้อมูล) |
| DB3 | Net Worth chart | แสดง Net Worth progression (line chart) |
| DB4 | Ratio cards | แสดง Financial Ratios ล่าสุด 7 ตัว เป็น card summary |
| DB5 | Category trend | แสดง trend ของทุก series พร้อมกันเสมอ (Income, Total Expense, Assets, Debts) — ไม่มี toggle |

### 3.5 Copy to Next Year

| # | Feature | Acceptance Criteria |
|---|---------|---------------------|
| C1 | Copy structure | ปุ่ม "Copy to [Next Year]" → copy รายการทั้งหมด (names + categories) ของปีปัจจุบัน |
| C2 | No amounts copied | ทุก amount ใน next year เริ่มต้นเป็น 0 |
| C3 | Confirmation dialog | แสดง dialog ยืนยันก่อน copy เพราะจะ overwrite ถ้า next year มีข้อมูลอยู่แล้ว |
| C4 | Idempotent | ถ้า next year มี items อยู่แล้ว ถาม user ว่าจะ merge หรือ replace |

### 3.6 Private Financial Projection

| # | Feature | Acceptance Criteria |
|---|---------|---------------------|
| P1 | Starting assets | ดึง Assets − Debts (Net Worth) จากเดือนล่าสุดที่มีข้อมูลอัตโนมัติ |
| P2 | Scenario inputs | Fields: Annual Return Rate (%), Inflation Rate (%), Monthly Savings (฿), Annual Salary Growth Rate (%), One-time Expenses per year (฿, optional), Projection Years (1–10) |
| P3 | Scenario chart | Line chart แสดง projected net worth รายปี 1–10 ปี |
| P4 | Goal-based inputs | Fields: Target Amount (฿), Target Age (years from now) |
| P5 | Goal calculation | คำนวณ required monthly savings เพื่อบรรลุเป้าหมาย แสดงผลเป็น "ต้องออม X บาท/เดือน" |
| P6 | Dual view | แสดงทั้ง Scenario Simulation และ Goal-based Planning ในหน้าเดียว (สองส่วน) |

**Formulas:**
- Scenario projection (per year step, annual compounding):
  - `savings_t = monthly_savings × 12 × (1 + salary_growth_rate)^t`
  - `net_worth_t = net_worth_{t-1} × (1 + return_rate) + savings_t − one_time_expense`
  - ปรับ inflation: `real_net_worth_t = net_worth_t / (1 + inflation_rate)^t`
- Goal-based (solve for required monthly savings, simplified, ignoring salary growth):
  - `PMT = (FV − PV × (1+r)^n) × r / ((1+r)^n − 1)`  
    โดย r = annual_return_rate, n = target_years, FV = goal_target_amount, PV = current net worth

---

## 4. Tech Stack

### Backend

| Component | Choice | Version |
|-----------|--------|---------|
| Runtime | .NET | 8.0 LTS |
| Framework | ASP.NET Core Web API | 8.0 |
| ORM | Entity Framework Core | 8.x |
| Database | SQL Server | 2019+ |
| Auth | ASP.NET Core Identity + Google OAuth2 | — |
| Token | JWT Bearer | — |

### Frontend

| Component | Choice | Notes |
|-----------|--------|-------|
| Framework | React | 18.x |
| Language | TypeScript | strict mode |
| Build tool | Vite | fast HMR |
| Styling | Tailwind CSS | utility-first |
| Charts | ApexCharts (react-apexcharts) | rich chart types |
| State | Zustand หรือ React Query (TanStack) | server state via React Query |
| HTTP | Axios หรือ fetch + React Query | — |

### Deployment

| Component | Choice |
|-----------|--------|
| Web Server | IIS บน Windows Server |
| Backend | IIS hosting ด้วย ASP.NET Core Module (ANCM) |
| Frontend | Static files served by IIS หรือ ASP.NET Core |
| Database | SQL Server บน Windows Server |
| HTTPS | IIS SSL certificate (required สำหรับ Google OAuth) |

---

## 5. Project Structure

```
FinancialProjection/
├── src/
│   ├── FinancialProjection.API/          # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── LineItemsController.cs
│   │   │   ├── EntriesController.cs
│   │   │   ├── DashboardController.cs
│   │   │   └── ProjectionController.cs
│   │   ├── Models/                        # EF Core entities
│   │   │   ├── User.cs
│   │   │   ├── LineItem.cs
│   │   │   ├── MonthlyEntry.cs
│   │   │   └── ProjectionSettings.cs
│   │   ├── DTOs/                          # Request/Response DTOs
│   │   ├── Services/
│   │   │   ├── FinancialRatioService.cs
│   │   │   └── ProjectionService.cs
│   │   ├── Data/
│   │   │   └── AppDbContext.cs
│   │   ├── Migrations/
│   │   └── Program.cs
│   │
│   └── FinancialProjection.Web/          # React + Vite frontend
│       ├── src/
│       │   ├── pages/
│       │   │   ├── LoginPage.tsx
│       │   │   ├── DataEntryPage.tsx
│       │   │   ├── DashboardPage.tsx
│       │   │   └── ProjectionPage.tsx
│       │   ├── components/
│       │   │   ├── YearGrid/
│       │   │   ├── RatioCards/
│       │   │   ├── Charts/
│       │   │   └── ProjectionForm/
│       │   ├── stores/                    # Zustand stores
│       │   ├── api/                       # API client functions
│       │   ├── types/                     # TypeScript types
│       │   └── utils/
│       ├── index.html
│       ├── vite.config.ts
│       └── tsconfig.json
│
├── docs/
│   └── ideas/
│       └── financial-projection.md
├── SPEC.md
└── README.md
```

---

## 6. Database Schema

```sql
-- Users (managed by ASP.NET Identity, extended)
Users
  Id            NVARCHAR(450) PK
  Email         NVARCHAR(256) NOT NULL UNIQUE
  DisplayName   NVARCHAR(100)
  GoogleId      NVARCHAR(100) UNIQUE
  CreatedAt     DATETIME2 DEFAULT GETUTCDATE()

-- LineItems — template rows per user per year per tab
LineItems
  Id            INT IDENTITY PK
  UserId        NVARCHAR(450) FK -> Users.Id
  Year          INT NOT NULL
  Tab           NVARCHAR(20) NOT NULL        -- 'Income'|'Expenses'|'Assets'|'Debts'
  SubCategory   NVARCHAR(30)                 -- 'Fixed'|'Variable'|'Investment'|'Saving'|NULL
  Name          NVARCHAR(100) NOT NULL
  SortOrder     INT NOT NULL DEFAULT 0
  IsDefault     BIT NOT NULL DEFAULT 0       -- system default vs user-added
  CreatedAt     DATETIME2 DEFAULT GETUTCDATE()
  INDEX IX_LineItems_User_Year (UserId, Year)

-- MonthlyEntries — amount per line item per month
MonthlyEntries
  Id            INT IDENTITY PK
  LineItemId    INT FK -> LineItems.Id
  Month         TINYINT NOT NULL             -- 1-12
  Amount        DECIMAL(18,2) NOT NULL DEFAULT 0
  UpdatedAt     DATETIME2 DEFAULT GETUTCDATE()
  UNIQUE (LineItemId, Month)

-- ProjectionSettings — per user (latest overrides)
ProjectionSettings
  Id                    INT IDENTITY PK
  UserId                NVARCHAR(450) FK -> Users.Id UNIQUE
  AnnualReturnRate      DECIMAL(5,4)           -- e.g. 0.0700 = 7%
  InflationRate         DECIMAL(5,4)           -- e.g. 0.0300 = 3%
  MonthlySavings        DECIMAL(18,2)
  AnnualSalaryGrowth    DECIMAL(5,4)           -- e.g. 0.0500 = 5% salary growth per year
  OneTimeExpensePerYear DECIMAL(18,2)          -- optional, e.g. vacation, major purchase
  ProjectionYears       TINYINT DEFAULT 10
  GoalTargetAmount      DECIMAL(18,2)
  GoalTargetYears       TINYINT
  UpdatedAt             DATETIME2 DEFAULT GETUTCDATE()
```

---

## 7. API Design

Base path: `/api/v1`  
Auth: Bearer JWT token ใน Authorization header

### Auth
```
GET  /auth/google                    → redirect to Google OAuth
GET  /auth/callback                  → handle OAuth callback, return JWT
POST /auth/logout                    → invalidate session
GET  /auth/me                        → return current user info
```

### Line Items
```
GET    /lineitems?year={year}&tab={tab}   → list line items ของ user ปีนั้น
POST   /lineitems                         → create custom line item
PUT    /lineitems/{id}                    → rename item
DELETE /lineitems/{id}                    → delete item (cascade entries)
POST   /lineitems/copy-to-year            → copy structure to next year
```

### Monthly Entries
```
GET  /entries?year={year}&tab={tab}       → all entries for year+tab (grid data)
PUT  /entries/{lineItemId}/{month}        → upsert amount for specific cell
```

### Dashboard
```
GET  /dashboard/ratios?year={year}&month={month}   → 7 ratios for period
GET  /dashboard/trend?year={year}                  → monthly trend for year
GET  /dashboard/trend/all                          → yearly trend all-time
```

### Projection
```
GET  /projection/settings              → get saved settings
PUT  /projection/settings              → save settings
GET  /projection/scenario              → return projected values (uses saved settings)
GET  /projection/goal                  → return required monthly savings
```

---

## 8. Code Style

### C# / Backend
- Naming: PascalCase classes/methods, camelCase variables
- Controllers เป็น thin wrappers — business logic ใน Services
- Services รับ injectable dependencies (ทดสอบได้)
- ทุก API endpoint ต้อง return standard response: `{ success, data, error }`
- Async/await ทุกที่ที่ I/O
- ใช้ `[Authorize]` attribute ทุก controller ยกเว้น AuthController
- ตรวจ userId จาก JWT claim ก่อน DB query ทุกครั้ง (never trust client-supplied userId)

### TypeScript / Frontend
- Strict TypeScript (no `any`)
- Component ขนาดเล็ก single responsibility
- Custom hooks สำหรับ API calls (`useEntries`, `useRatios`, etc.)
- ไม่ใช้ inline styles — ใช้ Tailwind classes เท่านั้น
- Format ตัวเงิน: ใช้ `Intl.NumberFormat('th-TH', { style: 'currency', currency: 'THB' })`

---

## 9. Testing Strategy

### Backend (xUnit)
- **Unit tests**: FinancialRatioService, ProjectionService — ทดสอบ formulas ด้วย known inputs
- **Integration tests**: API endpoints ด้วย in-memory DB หรือ TestServer
- ทุก ratio formula ต้องมี test case สำหรับ: normal case, denominator = 0, negative values

### Frontend (Vitest + React Testing Library)
- **Unit tests**: คำนวณ totals ใน grid, formatting functions
- **Component tests**: YearGrid render ถูกต้อง, inline edit flow

### Manual E2E (ก่อน release)
- ทดสอบตาม Verification checklist ใน docs/ideas/financial-projection.md

---

## 10. Boundaries

### Always Do
- ตรวจสอบ userId จาก JWT token ก่อน DB query ทุก endpoint
- Return `null`/`"—"` เมื่อ denominator = 0 (ratios)
- Validate ทุก input ที่ system boundary (controller layer) ด้วย FluentValidation หรือ Data Annotations
- ใช้ HTTPS เท่านั้น (required สำหรับ Google OAuth + sensitive financial data)
- Parameterized queries เสมอ (EF Core จัดการให้ — ห้ามใช้ raw SQL string concatenation)

### Ask First About
- การเพิ่ม financial ratio ใหม่ที่ไม่ได้ระบุใน spec
- การเปลี่ยน formula ของ ratio หรือ projection
- การเพิ่ม tab หรือ sub-category ใหม่
- UI/UX changes ที่กระทบ data entry workflow หลัก

### Never Do
- ไม่ copy amounts ใน "Copy to next year" (copy structure เท่านั้น)
- ไม่แสดงข้อมูลของ user อื่น ไม่ว่ากรณีใด
- ไม่เก็บ Google access token ใน DB — ใช้แค่ profile info (email, name, google_id)
- ไม่ export ข้อมูลออกนอกระบบ (ไม่มี export feature)
- ไม่สร้าง admin role หรือ cross-user views
- ไม่เพิ่ม multi-currency (THB เท่านั้น)
- ไม่ log sensitive financial amounts ใน application logs

---

## 11. Default Line Items (seed data per new user+year)

เมื่อ user สร้างปีใหม่ (ครั้งแรก) ระบบ seed รายการเริ่มต้นเหล่านี้:

**Income — Fixed:** เงินเดือน, Bonus  
**Income — Variable:** Freelance, ดอกเบี้ย/เงินปันผล  
**Expenses — Fixed:** ค่าเช่า/ผ่อนบ้าน, ค่าผ่อนรถ, ค่าประกัน, ค่าโทรศัพท์/internet  
**Expenses — Variable:** ค่าอาหาร, ค่าเดินทาง, ค่าสังสรรค์, ค่าใช้จ่ายอื่นๆ  
**Expenses — Investment:** หุ้น, กองทุน, RMF/SSF  
**Expenses — Saving:** เงินออม  
**Assets:** เงินสด/ออมทรัพย์, กองทุน/หุ้น, อสังหาริมทรัพย์  
**Debts:** หนี้บัตรเครดิต, สินเชื่อรถยนต์, สินเชื่อบ้าน  

User สามารถลบหรือเพิ่มรายการเองได้หลัง seed

---

## 12. Resolved Decisions

| # | คำถาม | คำตอบ |
|---|-------|-------|
| 1 | Projection inputs เพิ่มเติม? | ใช่ — เพิ่ม **Annual Salary Growth Rate (%)** และ **One-time Expense per Year (฿)** |
| 2 | Dashboard charts toggle series? | **แสดงทุก series เสมอ** — ไม่มี toggle |
| 3 | ปีที่ไม่มีข้อมูล แสดงใน All-time trend? | **ไม่แสดง** — แสดงเฉพาะปีที่มี entry อย่างน้อย 1 รายการ |
