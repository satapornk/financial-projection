# ADR 0002: Scope All Financial Data By Authenticated User

## Status

Accepted

## Context

Financial records are private. The app has no admin dashboard, no shared accounts, no collaboration, and no cross-user reporting. Every line item, monthly entry, dashboard result, and projection setting must belong to exactly one authenticated user.

Accepting `userId` from the client would make it too easy to introduce accidental cross-user reads or writes.

## Decision

Every protected API endpoint derives `userId` from the authenticated JWT claim, not from route parameters, query parameters, or request bodies.

Database queries must be scoped by that authenticated user. Ownership checks should happen before mutating or deleting resources such as line items and monthly entries.

## Consequences

Benefits:

- preserves the core privacy promise of the application
- removes ambiguity about data ownership
- keeps controllers and services aligned around one scoping rule
- reduces the chance of insecure direct object reference bugs

Tradeoffs:

- admin support or cross-user analytics would require a new explicit authorization model
- tests and future endpoints need to set up authenticated user context correctly
- some queries require joins through `LineItem` ownership rather than only entry IDs

Future changes should treat cross-user access as out of scope unless a new ADR supersedes this one.

