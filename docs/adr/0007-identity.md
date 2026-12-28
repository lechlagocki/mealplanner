# 0007. User identity and authentication

- **Status:** Accepted
- **Date:** 2026-12-28 (proposed 2026-12-14)
- **Related:** PRD sections 2 and 7; roadmap Stage 1a and 1b; ADRs 0003 and 0011; AGENTS.md security rules

## Context

The application serves a household of any size, plus occasional guests. Only some of these people need to sign in: those who cook and edit, and those who want to record their own portions. Others, such as small children, are participants without an account. The application is intended to be self-hostable after the learning phase (planned around August 2027), so identity must not require Azure to operate. The API serves the React application from the same origin (ADR 0003).

Roles and permissions are defined in ADR 0011. This ADR covers only how people sign in.

## Options considered

1. ASP.NET Core Identity with cookie authentication: self-hostable and integrated with the application; the application owns account lifecycle and recovery.
2. Entra External ID: managed external identity and useful Azure learning, but creates an external service dependency and needs a portability plan.
3. Another external identity provider: can reduce application-managed credentials, but introduces provider cost, configuration and availability dependencies.

## Decision

Choose option 1. It works the same on Azure, a VPS and a home laptop, and a cookie is the simplest fit for a same-origin browser application. Tokens are not stored in browser storage.

### Accounts

- There is no public registration. An owner creates an account for a participant, and the person sets their password through a single-use, expiring link that an owner passes on. No email service is required.
- Do not expose the built-in Identity API endpoints as a whole, because they include public registration. Add only the endpoints the application needs.
- A forgotten password is handled with a new link from an owner. The first owner account, and recovery of a locked-out owner, use a command run on the server, not a web endpoint.
- Removing an account or changing its role ends its active sessions.

### Sessions and security

- Cookies are `HttpOnly`, `Secure` and `SameSite=Lax` or stricter. State-changing requests require antiforgery protection.
- Lockout and rate limiting apply to sign-in and password-setting endpoints.
- ASP.NET Core Data Protection keys are persisted outside the container and protected. Otherwise every restart, deployment or scale-to-zero signs everyone out.
- The household, participant and role are resolved on the server from the signed-in account, never from an ID supplied by the client.

### Placement

- Identity code lives in the API host and its tables in a separate `identity` schema. Business modules do not reference Identity packages.
- The Households module stores the optional link between a participant and an account ID.

## Consequences

There is no external identity cost or dependency, but the project is responsible for password storage settings, updates, recovery and backups of account data. Entra External ID and OpenID Connect are not practised in this project; workload identity with OIDC is still covered by the deployment pipeline (ADR 0004). Tests must cover rejected anonymous access, expired and reused password links, the limits of the limited role, and rejection of access to another household's data.

## Revisit criteria

Revisit if the application becomes public, needs sign-in through external providers, or gains a client that cannot use cookies. The Stage 4 MCP server is a likely case and needs its own authentication decision. Passkeys may be added later without changing this decision.
