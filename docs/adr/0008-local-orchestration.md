# 0008. Local orchestration: Docker Compose first, Aspire from Stage 2

- **Status:** Accepted
- **Date:** 2026-12-27
- **Related:** roadmap stages 0–2; ADRs 0001 and 0003

## Context

The application must run locally with its dependencies. In Stages 0–1 these are the API, frontend and PostgreSQL. Stage 2 adds a worker, messaging emulator or local messaging dependency, and traces across asynchronous processing. The target hosting format after the learning phase is Docker Compose (ADR 0003). The author wants to refresh Compose before introducing Aspire.

## Options considered

1. Docker Compose only: simplest and widely used; tracing and multi-process debugging are configured manually.
2. Aspire from the start: offers service discovery, diagnostics and an integrated development experience, but provides limited benefit with one API and a database; Compose is still needed for hosting.
3. Compose from Stage 0, add Aspire at the start of Stage 2: keeps the initial setup small and introduces Aspire when multiple processes and distributed traces provide value.

## Decision

Choose option 3.

- Compose is used from Stage 0 and remains the hosting format after Aspire is introduced.
- Aspire is for local development only. Terraform deploys to Azure; Helm is used in Stage 3 on a local kind cluster and in the optional AKS lab (ADR 0004).
- Modules must never reference Aspire packages. They read ordinary configuration such as connection strings and OTLP endpoints.
- Aspire and Compose must describe equivalent application configuration and required dependencies. Avoid maintaining different environment-specific behaviour.
- CI builds the image and verifies the Compose setup, including service health/readiness and API connectivity to required dependencies, not merely container startup.

## Consequences

The application is proven to run without Aspire and Azure from the first stage. From Stage 2 there are two local orchestration descriptions that can drift; CI checks reduce this risk. Aspire can be removed by deleting AppHost and ServiceDefaults and registering OpenTelemetry and health checks directly in the application/host setup.

## Revisit criteria

Revisit only if Compose no longer provides the required hosting/development workflow or if Aspire introduces a material operational burden. Keep the ability to deploy through Compose regardless of local development tooling.
