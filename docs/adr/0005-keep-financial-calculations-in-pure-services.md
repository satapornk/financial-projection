# ADR 0005: Keep Financial Calculations In Pure Services

## Status

Accepted

## Context

Financial ratios and projections are core trust points for the product. They need to be understandable, testable, and stable. Mixing formulas deeply into controllers, database queries, or UI components would make them harder to verify and easier to break.

The project already has focused xUnit tests for financial ratios, projections, and seed behavior.

## Decision

Keep financial formulas in service methods that can be tested without HTTP or database dependencies where practical.

Examples:

- `FinancialRatioService.Calculate`
- `ProjectionService.CalculateScenario`
- `ProjectionService.CalculateGoalPmt`

Async service methods may gather data from the database, but pure calculation methods should remain isolated and covered by unit tests.

## Consequences

Benefits:

- formulas can be tested with known inputs
- edge cases such as zero denominators and zero return rate are easier to lock down
- controllers stay thin
- frontend can trust backend-calculated financial outputs

Tradeoffs:

- DTOs or intermediate calculation inputs may need to be explicit
- some query code must adapt database records into calculation inputs
- formula changes require updating tests and documentation together

Future changes to ratio or projection formulas should be treated as product decisions, not incidental refactors.

