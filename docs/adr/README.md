# Architecture Decision Records

This directory records important architecture and product decisions for the Financial Projection Platform.

Use ADRs to answer:

- what decision was made
- why it was made
- what tradeoffs it creates
- what future changes should respect or revisit

## Index

- [ADR 0001: Use Google OAuth And JWT](0001-use-google-oauth-and-jwt.md)
- [ADR 0002: Scope All Financial Data By Authenticated User](0002-scope-financial-data-by-authenticated-user.md)
- [ADR 0003: Use Month-Based Data Entry As The Primary Workflow](0003-use-month-based-data-entry.md)
- [ADR 0004: Copy Line Item Structure Without Amounts](0004-copy-line-item-structure-without-amounts.md)
- [ADR 0005: Keep Financial Calculations In Pure Services](0005-keep-financial-calculations-in-pure-services.md)
- [ADR 0006: Use TanStack Query For Server State](0006-use-tanstack-query-for-server-state.md)

## Template

```md
# ADR 0000: Title

## Status

Proposed | Accepted | Superseded

## Context

What situation, constraint, or problem forced this decision?

## Decision

What did we choose?

## Consequences

What gets easier, what gets harder, and what future work should respect?
```

