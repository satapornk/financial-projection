# ADR 0004: Copy Line Item Structure Without Amounts

## Status

Accepted

## Context

Users often want the same income, expense, asset, and debt rows in the next year. However, financial amounts are observations for a specific month and year. Copying amounts forward would create misleading historical or projected data.

The app needs a convenient way to set up the next year while keeping actual monthly entries clean.

## Decision

The copy-to-year workflow copies line item structure only:

- tab
- subcategory
- name
- sort order
- default/custom structure metadata as implemented

It does not copy monthly entry amounts or notes.

When the target year already has structure, the API first reports conflicts. The user can then choose:

- `merge`: add only missing items
- `replace`: remove target-year structure and copy all source structure again

## Consequences

Benefits:

- preserves financial data correctness
- makes new-year setup faster
- keeps the operation understandable and reversible at the structure level
- avoids silently creating fake monthly history

Tradeoffs:

- users must manually enter recurring amounts again
- a future recurring-template feature would need separate semantics
- replace mode must be handled carefully because it deletes target-year structure and related entries

Future changes should keep "copy structure" distinct from "copy actuals" or "create forecasts."

