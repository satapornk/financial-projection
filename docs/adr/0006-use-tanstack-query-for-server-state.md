# ADR 0006: Use TanStack Query For Server State

## Status

Accepted

## Context

The React app reads and mutates server-owned data across entries, line items, dashboard trends, ratios, projection settings, and auth-protected endpoints. This data needs caching, refresh behavior, loading states, and mutation invalidation.

At the same time, the app has very little true global client state beyond authentication and locale.

## Decision

Use TanStack Query for server state and Zustand for small client-owned stores.

Server state belongs in hooks such as:

- `useEntries`
- `useLineItems`
- `useRatios`
- `useDashboardTrend`
- `useProjection`

Client state belongs in Zustand only when it is not server-owned, such as:

- auth token and current auth state
- locale selection

## Consequences

Benefits:

- keeps API loading and mutation behavior consistent
- reduces manual cache and refresh code
- avoids spreading server data through ad hoc global stores
- makes UI components depend on focused hooks rather than raw Axios calls

Tradeoffs:

- query keys must be designed carefully
- mutations need invalidation or cache updates to keep screens fresh
- developers must distinguish server-owned data from local UI state

Future frontend work should add API access through typed API clients and query hooks instead of calling Axios directly from page components.

