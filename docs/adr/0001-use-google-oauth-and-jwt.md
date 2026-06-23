# ADR 0001: Use Google OAuth And JWT

## Status

Accepted

## Context

The app handles sensitive personal financial data, so authentication should avoid custom password management. The target user is an individual who benefits from a low-friction login flow. The backend also needs a simple way to identify the current user on every protected API request.

The deployment target is an ASP.NET Core API and React SPA hosted on IIS, with HTTPS available for production.

## Decision

Use Google OAuth2 as the only login provider. After Google authentication succeeds, the backend creates or updates the local `ApplicationUser` and issues a JWT for the frontend.

The frontend stores the JWT through the Zustand auth store and the Axios API client attaches it as:

```text
Authorization: Bearer <token>
```

The backend reads the authenticated user from JWT claims, especially `ClaimTypes.NameIdentifier`.

## Consequences

Benefits:

- avoids building and securing an email/password system
- keeps login simple for a personal finance app
- lets API endpoints identify the current user without server-side session storage
- fits naturally with ASP.NET Core authentication middleware

Tradeoffs:

- production must configure Google OAuth redirect URIs correctly
- HTTPS is mandatory for production
- frontend token storage must be treated carefully because XSS could expose the token
- adding another identity provider later requires auth flow and user-linking decisions

Future changes should not introduce email/password auth or extra providers without an explicit product and security decision.

