# Financial Projection Platform

## Problem Statement

**"How Might We** สร้างเครื่องมือ Financial Tracking ที่ช่วยให้คนทั่วไปบันทึกข้อมูลการเงินรายเดือนได้ง่าย เห็น Financial Health แบบ real-time และ simulate อนาคตการเงินได้ — บน Windows Server stack?"

---

## Recommended Direction

**Hybrid Year-Grid + Drill-down** — ดู summary ทั้งปีเป็น spreadsheet-style grid (12 เดือนแนวนอน, รายการแนวตั้ง) คลิกเพื่อ edit ข้อมูลในเดือนนั้น

เหตุผล:
- รองรับ requirement "summary ทั้งแนวตั้งแนวนอน"
- ผู้ใช้ที่คุ้นเคย Excel จะ familiar
- ง่ายต่อการทำ Copy to next year (copy แค่ row structure ไม่ copy amounts)
- Dashboard แยกหน้าต่างหาก เน้น charts/trends

---

## Tech Stack

| Layer | Technology | เหตุผล |
|-------|-----------|--------|
| **Backend** | ASP.NET Core Web API (.NET 8, C#) | Native IIS support, EF Core สำหรับ SQL Server, built-in Google OAuth |
| **Frontend** | React + TypeScript + Vite | SPA deploy เป็น static files บน IIS, rich chart ecosystem |
| **Charts** | ApexCharts หรือ Recharts | Trend lines, ratio visualizations |
| **Auth** | ASP.NET Core Identity + Google OAuth2 | JWT tokens, Google Login |
| **ORM** | Entity Framework Core | Type-safe queries, code-first migrations |
| **Database** | SQL Server | ตามที่กำหนด |
| **Deployment** | Windows Server + IIS | ตามที่กำหนด |

---

## MVP Scope

### Core Data Entry — 4 Tabs

| Tab | หมวดหมู่ | Sub-categories |
|-----|---------|----------------|
| Income | รายรับ | Fixed, Variable |
| Expenses | รายจ่าย | Fixed, Variable, Investment, Saving |
| Assets | ทรัพย์สิน | (custom items) |
| Debts | หนี้สิน | (custom items) |

- รายการ custom ที่ user เพิ่มเองได้ (scoped ต่อ user + year)
- Summary totals ทั้งแนวตั้ง (per item) และแนวนอน (12 เดือน + yearly total)

### Financial Ratios (คำนวณ auto)

```
Net Worth          = Assets − Debts
Survival Ratio     = Fixed Expenses / Available Cash
                     (Available Cash = Total Income − Total Expenses)
Debt-to-Asset      = Debts / Assets
Fixed Expense Ratio   = Fixed Expense / Assets
Variable Expense Ratio = Variable Expense / Assets
Investment Ratio   = Investment / Assets
Savings Ratio      = Savings / Assets
```

### Dashboard
- **Year filter** → Line chart trend 12 เดือนในปีนั้น
- **All-time filter** → Line chart trend รายปี
- Net Worth progression chart

### Copy to Next Year
- Copy รายการ (line item names + categories structure) เท่านั้น
- ไม่ copy ยอดเงิน — amounts เริ่มต้นเป็น 0 ให้ user กรอกใหม่

### Private Financial Projection
- **Scenario Simulation**: ใส่ inflation rate, expected return rate, monthly savings → project net worth สูงสุด 10 ปี
- **Goal-based Planning**: ตั้ง target (เช่น เกษียณอายุ 55 ด้วยเงิน 10M) → คำนวณว่าต้องออมเดือนละเท่าไหร่
- Starting point = asset/debt ล่าสุดจาก actual data

### Auth & Multi-tenancy
- Google Login (OAuth2) — only auth method
- ทุก user ดูได้เฉพาะข้อมูลตัวเอง (full data isolation)
- ไม่มี admin role, ไม่มี cross-user comparison

---

## Key Assumptions to Validate

- [ ] **Google OAuth บน IIS** — ต้องการ HTTPS + SSL cert + redirect URI ใน Google Console — ทดสอบก่อนสร้าง auth flow
- [ ] **Custom line items scoped ต่อ year** — "Copy to next year" เป็น UX ที่เพียงพอสำหรับ recurring items
- [ ] **Available Cash = Total Income − Total Expenses** — ยืนยันแล้ว ใช้สูตรนี้สำหรับ Survival Ratio
- [ ] **Projection inputs** — ต้องระบุ fields ที่จำเป็นทั้งหมดใน Projection form (inflation %, return %, salary growth %, target amount, target age, etc.)

---

## Not Doing (and Why)

- **Mobile App** — web responsive เพียงพอ, ไม่ต้องการ native app complexity
- **Bank Integration / Auto-import** — sensitive, ต้องการ fintech compliance, out of scope
- **Export Excel/PDF** — ไม่จำเป็น (ตามที่ user ยืนยัน)
- **Email/Password Auth** — Google OAuth เพียงพอ, ลด attack surface
- **Multi-currency** — single currency (THB), simplify calculations
- **Social/Sharing features** — personal finance ควร private
- **Admin role / cross-user dashboard** — ไม่จำเป็น (ตามที่ user ยืนยัน)
- **Real-time collaboration** — ข้อมูลส่วนตัว ไม่ต้องการ concurrent editing

---

## Implementation Order

1. Database schema (Users, Years, Categories, LineItems, MonthlyEntries, ProjectionSettings)
2. ASP.NET Core Web API + EF Core + SQL Server migrations
3. Google OAuth integration + JWT auth middleware
4. Data entry API endpoints + React Year-grid frontend
5. Financial ratio calculation service
6. Dashboard + charts (ApexCharts/Recharts)
7. Copy to next year feature
8. Private Financial Projection module (Scenario + Goal-based, max 10 years)

---

## Verification (End-to-End Test Plan)

1. **Auth**: Google OAuth login → redirect กลับ app → user record ใน DB
2. **Data entry**: กรอก Jan–Dec → summary totals ถูกต้องทั้งแนวตั้ง/แนวนอน
3. **Custom items**: เพิ่ม custom line item → ปรากฏเฉพาะ user นั้น ปีนั้น
4. **Ratios**: ตรวจสูตรแต่ละ ratio ด้วย known test data
5. **Copy to next year**: copy แล้ว amounts = 0 แต่ line items ครบ
6. **Dashboard year filter**: เห็น 12-month trend ถูกต้อง
7. **Dashboard all-time**: เห็น yearly trend ถูกต้อง
8. **Projection**: ใส่ assumptions → chart projected net worth curve ถูกต้องตาม formula
9. **Data isolation**: login user B → ไม่เห็นข้อมูลของ user A
