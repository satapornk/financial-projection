# Codebase Improvement Tracker

รวมทุก plan และ review ไว้ที่เดียว — mark `[x]` พร้อมวันที่เมื่อทำเสร็จ

---

## Review: 2026-04-13 — Full Codebase Review (5-Axis)

รีวิวครอบคลุม API controllers, services, data layer, frontend hooks, pages, components และ tests ทั้งหมด

### 🔴 Critical — ต้องแก้ก่อน

- [ ] **[security] `AuthController.cs:59`** — JWT token ถูกส่งผ่าน URL query string (`?token=...`) ทำให้ token รั่วเข้า browser history, server logs, และ Referer headers — ควรเปลี่ยนเป็น HTTP-only cookie แทน หรืออย่างน้อย redirect ไปยัง fragment (`#token=...`) เพื่อไม่ให้ token ถูก log บน server

- [ ] **[security] `AuthController.cs:58`** — `frontendUrl` ดึงจาก config array index 0 โดยตรง (`config["Cors:AllowedOrigins:0"]`) ทำให้ถ้า config ผิดหรือว่างจะ redirect ไป `http://localhost:5173` ใน production — ควร validate ว่า origin ที่ redirect ไปอยู่ใน allowlist เสมอ

- [ ] **[security] `Program.cs` (ไม่มี global exception handler)** — `GetUserId()` ทุก controller throw `UnauthorizedAccessException` แบบ unhandled ถ้า JWT claim หายไป ซึ่งจะทำให้ ASP.NET Core return 500 พร้อม stack trace ใน development mode แทนที่จะเป็น 401 — เพิ่ม `app.UseExceptionHandler` หรือ middleware จัดการ `UnauthorizedAccessException` ให้ return 401

- [ ] **[security] `web.config` (frontend)** — ไม่มี `Content-Security-Policy` header ทำให้ XSS attacks สามารถ load external scripts ได้ — เพิ่ม CSP header ที่เข้มงวดใน `<customHeaders>`

### 🟠 High — แก้สัปดาห์นี้

- [ ] **[correctness] `SeedDataService.cs:49`** — ใช้ synchronous `.Any()` ใน async method (`SeedIfEmptyAsync`) ซึ่งจะ block thread pool thread — เปลี่ยนเป็น `await db.LineItems.AnyAsync(...)` 

- [ ] **[correctness] `LineItemsController.cs:23`** — `GetLineItems` ไม่ validate ค่า `tab` parameter ทำให้ user ส่ง tab ค่าอะไรก็ได้และ query จะ return empty list โดยไม่มี error — เพิ่ม validation เหมือนใน `EntriesController` หรือเพิ่ม validator

- [ ] **[correctness] `FinancialRatioService.cs:30`** — `SurvivalRatio` คำนวณเป็น `FixedExpenses / AvailableCash` แต่ `AvailableCash = Income - TotalExpenses` ซึ่งรวม FixedExpenses อยู่แล้ว ทำให้ถ้า income < expenses (AvailableCash < 0) ratio จะเป็นลบ และไม่มี guard — ควรเพิ่ม test case สำหรับ negative available cash และชี้แจงใน comments ว่า behavior ที่คาดหวังคืออะไร

- [ ] **[error handling] `DataEntryPage.tsx:67`** — `handleDelete` ไม่มี try/catch ทำให้ถ้า API call ล้มเหลว error จะ unhandled และ UI ไม่แสดง feedback อะไรกับ user — เพิ่ม try/catch และ error state เหมือน `handleAdd`

- [ ] **[correctness] `useEntries.ts:32`** — optimistic update เปลี่ยน UI ก่อน API call สำเร็จ แต่ถ้า API ล้มเหลวก็ไม่มี rollback ทำให้ UI แสดงค่าผิด — เพิ่ม rollback logic ใน catch block (เก็บ prev state ก่อน update แล้ว restore ถ้า error)

- [ ] **[validation] `ProjectionController.cs:36`** — `UpdateSettings` validate แค่ `ProjectionYears` แต่ไม่ validate rate fields (อาจส่ง rate > 1 หรือลบมาก ๆ ได้) และไม่ validate `GoalTargetYears` ทั้งที่ frontend validate ไว้ที่ 1-100 — เพิ่ม server-side validation ด้วย FluentValidation validator

- [ ] **[architecture] `useAuth.ts`** — CLAUDE.md ระบุว่าใช้ Zustand สำหรับ auth state แต่ implementation จริงเป็น custom hook ที่อ่าน `localStorage` โดยตรงทุกครั้ง render ไม่มี reactive state — ถ้า token ถูกเพิ่ม/ลบ จาก tab อื่น component จะไม่ re-render และ `useMemo([token])` จะไม่ทำงานเพราะ `token` เป็น const ใน render ไม่ใช่ reactive dependency — ควรใช้ Zustand store หรือ `useState` + storage event listener

- [ ] **[perf] `DashboardController.cs:148`** — `activeYears.IndexOf(e.Year)` ถูก call ใน foreach loop ทำให้เป็น O(n²) เมื่อมีข้อมูลหลายปี — เปลี่ยนเป็น `Dictionary<int, int>` สำหรับ year-to-index mapping

### 🟡 Medium — ทำรอบถัดไป

- [ ] **[correctness] `ProjectionService.cs:157`** — `GoalTargetYears` cast เป็น `byte` โดยไม่ตรวจ range ก่อน ถ้า user ส่ง value > 255 จะ overflow เงียบ — เพิ่ม Clamp หรือ validation ก่อน cast

- [ ] **[correctness] `AuthCallback.tsx`** — ไม่ validate token ที่ได้รับจาก URL ก่อน store เข้า localStorage (ไม่ตรวจ format, expiry) ทำให้ถ้ามีการ tamper URL จะเก็บ token ขยะ — เพิ่ม basic JWT format validation ก่อน `localStorage.setItem`

- [ ] **[security] `appsettings.json`** — ไม่มี `.gitignore` ใน root ทำให้ `appsettings.Production.json` อาจถูก commit โดยไม่ตั้งใจ — สร้าง `.gitignore` ให้ครอบคลุม `appsettings.*.json` (ยกเว้น Development), `*.user`, `bin/`, `obj/`

- [ ] **[naming] `FinancialRatioService.cs:84`** — subcategory string `"Saving"` (singular) ไม่ตรงกับ `SubCategory` type `"Saving"` บน frontend แต่ตรงกัน อย่างไรก็ตาม string เหล่านี้ hardcoded ซ้ำในหลายไฟล์ (SeedDataService, FinancialRatioService, CreateLineItemRequest validator, frontend types) — สร้าง constants class หรือ enum กลางเพื่อลด magic strings

- [ ] **[perf] `EntriesController.cs:36`** — `.Include(l => l.MonthlyEntries)` load MonthlyEntries ทั้งหมดแล้วค่อย filter ใน memory แทนที่จะ filter ใน query — อาจไม่ใช่ปัญหาตอนนี้แต่ถ้า line item มี historical entries มาก ควร filter ใน DB แทน

- [ ] **[duplicate] Controllers (ทุกไฟล์)** — `GetUserId()` method เหมือนกันทุก controller ทั้ง 4 ไฟล์ — extract เป็น base controller class หรือ extension method

- [ ] **[error handling] `useProjection.ts:44`** — catch block กิน error ทุกชนิดรวมถึง network errors และ validation errors แต่แสดง message เดียวกันหมด ทำให้ debug ยาก — ควร log error ไปยัง console อย่างน้อย หรือ distinguish error types

- [ ] **[readability] `LineItemsController.cs:54-56`** — `SortOrder` calculation ใช้ null-coalescing ผิดลำดับ: `MaxAsync(l => (int?)l.SortOrder) + 1 ?? 1` จะ evaluate เป็น `(MaxAsync(...) + 1) ?? 1` ซึ่งให้ผลถูก แต่อ่านสับสน — ใส่วงเล็บให้ชัด: `(await db.LineItems.MaxAsync(...) ?? 0) + 1`

- [ ] **[dead files] `src/FinancialProjection.Web/`** — Zustand import ใน `package.json` แต่ไม่มีการใช้งานจริงในโค้ด (useAuth ใช้ localStorage โดยตรง) — ลบ dependency หรือ migrate useAuth ไปใช้ Zustand จริง ๆ

### 🟢 Low — เมื่อมีเวลา

- [ ] **[testing] `ProjectionServiceTests.cs`** — ไม่มี test case สำหรับ negative `annualReturnRate` หรือ `inflationRate > 1` (100%+) ซึ่ง `Math.Pow` จะยังทำงานแต่ output อาจ unexpected — เพิ่ม edge case tests

- [ ] **[testing] Tests ทั้งหมด** — ไม่มี integration test สำหรับ auth flow, copy-to-year conflict logic, หรือ optimistic update rollback — ครอบคลุมแค่ pure static methods กับ seeding

- [ ] **[readability] `DashboardController.cs:76-84`** — Tab name strings (`"Income"`, `"Expenses"`, `"Assets"`, `"Debts"`) hardcoded ใน switch statement — ควรใช้ constants เดียวกับ seeding

- [ ] **[perf] `RatioCards.tsx`** — แต่ละ page render เรียก `useRatios` ใหม่ทุก mount แม้ staleTime 30s จะช่วย แต่ `DataEntryPage` และ `DashboardPage` ต่างก็ render `RatioCards` แยกกัน ทำให้ TanStack Query cache key `['ratios', year, undefined]` จะใช้ร่วมกันได้ถ้า year เหมือนกัน — ตรวจสอบว่า query key ถูก share อย่างที่คาดไว้จริง ๆ

- [ ] **[readability] `ProjectionForm.tsx`** — form มี 8 controlled inputs พร้อม individual useState ทำให้ state management ซับซ้อน — อาจ refactor เป็น single `useReducer` หรือ form library เพื่อลด boilerplate
