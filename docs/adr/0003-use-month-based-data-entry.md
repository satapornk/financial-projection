# ADR 0003: Use Month-Based Data Entry As The Primary Workflow

## Status

Accepted

## Context

The original design included a spreadsheet-like year grid. During implementation, the product moved toward a month-based workflow. This better supports focused entry for the current month while still allowing cross-year navigation through `MonthSelector`.

The app still needs yearly and all-time summaries, but the main repeated user action is entering and reviewing one month at a time.

## Decision

Use month-based data entry as the primary workflow.

The Data Entry page order is:

1. page header
2. `MonthSelector`
3. ratio cards
4. financial tabs
5. `MonthView` content

`MonthSelector` controls month and year navigation. The old `YearSelector` is removed. `MonthView` remains mounted during refresh when rows already exist so local expand/collapse state is preserved.

## Consequences

Benefits:

- reduces visual density compared with a 12-month grid
- makes the common monthly update workflow more focused
- supports local group expand/collapse without large table complexity
- keeps ratio feedback close to the month being edited

Tradeoffs:

- users cannot edit all 12 months in one spreadsheet view
- yearly review depends more on dashboard and trend views
- future bulk-entry features need a separate design

Future changes should not reintroduce a year-grid as the default workflow without confirming the product direction. A secondary annual review view could still be added later.

