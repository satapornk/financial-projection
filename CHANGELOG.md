# Changelog

All notable changes to Financial Projection Platform are documented here.

---

## [1.2.0] — 2026-04-20

### Added
- **Inline edit mode** for line items — pencil ✎ button opens name input + subcategory select inline; ✓/✕ to save/cancel; dot color updates live while changing subcat
- **Per-entry notes** — note icon button on each item expands a note input row below; note saves on blur/Enter/Escape; icon highlights when a note exists
- `MonthlyEntry.Note` column (EF Core migration `AddEntryNote`); `UpsertEntryRequest` and `MonthAmountDto` include `note?: string`

### Changed
- Number inputs on Data Entry now format with Thai locale (commas) on blur and show raw number on focus with text pre-selected for immediate typing
- `฿` currency symbol removed from all Total rows
- `updateLineItem` API (was `renameLineItem`) now accepts `name` + `subCategory` — `RenameLineItemRequest` DTO extended accordingly
- `useEntries.updateEntry` includes `note` in optimistic state update so note changes are reflected immediately without a refetch

### Fixed
- Collapsed subcategory groups no longer expand after adding a new item — `DataEntryPage` keeps `MonthView` mounted during data refresh (checks `rows.length > 0`) instead of unmounting and losing local collapse state

---

## [1.1.2] — 2026-04-20

### Added
- `MonthView` subcategory groups are now collapsible — click header to toggle; chevron animates on collapse

### Changed
- `MonthSelector` now supports cross-year navigation — pressing `‹` on January goes to December of the prior year and vice versa; `YearSelector` dropdown removed
- `DataEntryPage` layout reordered: MonthSelector → RatioCards → Tabs → content (was: YearSelector+Copy → RatioCards → Tabs → MonthSelector → content)
- Copy-to-year trigger moved from standalone toolbar button to a compact icon button (`.copy-year-btn`) in the page-header right side

### Removed
- `YearSelector` component deleted (year navigation fully handled by MonthSelector)

### Fixed
- `aria-selected` / `aria-expanded` now use string `'true'/'false'` to satisfy jsx-a11y linter

---

## [1.1.1] — 2026-04-20

### Changed
- RatioCards restyled to pastel card variants (no border-top, colored backgrounds per metric)
- Active tab button now highlights with that category's pastel color (Income=teal, Expenses=rose, Assets=blue, Debts=amber)
- Subcategory group header font enlarged and weight increased for readability
- Income tab subcategory labels renamed: Fixed→Active (EN)/ทางตรง (TH), Variable→Passive (EN)/ทางอ้อม (TH)
- Background color changed to `#f8f9fd`

---

## [1.1.0] — 2026-04-19

### Added
- Month-by-month Data Entry UX replacing year spreadsheet grid
- `MonthSelector` component — navigate months with `‹ ›` arrows
- `MonthView` / `MonthItemRow` components — grouped item list per month, touch-friendly inputs
- `YearTrendChart` component — ApexCharts bar chart showing 12-month trend with subcat filter
- `LangToggle` component — TH/EN language switcher in topbar
- i18n system: `src/i18n/translations.ts` (TranslationKey union + th/en objects) + `useLocale` Zustand store

### Changed
- `DataEntryPage` rebuilt around month navigation (was 12-column year grid)
- `RatioCards` now accepts `month` prop to show ratios for the selected month

---

## [1.0.0] — 2026-04-01

### Added
- Phase 1–8 feature-complete: Income/Expenses/Assets/Debts tracking
- Google OAuth2 + JWT authentication
- Financial ratio cards (net worth, survival ratio, debt-to-asset, expense/investment/savings ratios)
- Dashboard with trend charts (income, expenses, net)
- Net worth projection (scenario-based + goal payment calculator)
- Copy-to-year feature with merge/replace conflict resolution
- 45 unit tests (FinancialRatioService, ProjectionService, SeedData)
- IIS deployment configuration (web.config for SPA + API)
