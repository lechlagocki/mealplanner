# 0002. Messaging for the recipe-import workflow

- **Status:** Accepted conditionally; mandatory review before Stage 2
- **Date:** 2026-12-14
- **Review deadline:** Before Stage 2 starts (planned 2027-03-08)
- **Related:** PRD S1–S2; roadmap Stage 2; ADRs 0005 and 0006

## Context

Recipe screenshot import is asynchronous and uses a durable multi-step workflow (a saga/state machine). The author already has professional experience with MassTransit and wants to practise a real saga. The project also needs a low-cost self-hosted option after the learning phase.

The original assessment recorded on 2026-12-14 stated that MassTransit v8 was Apache-2.0 and that vendor support was due to end on 2026-12-31. Treat this as a dated assessment, not a fact that should be assumed indefinitely; verify current licensing, package availability, maintenance and support immediately before Stage 2.

## Options considered

1. MassTransit 8: familiar and mature saga/state-machine model; the recorded support horizon creates maintenance risk.
2. MassTransit 9: assessed as requiring a commercial licence; re-check current terms before any use.
3. OpenTransit: community fork considered at the time; maturity and maintenance need verification.
4. Wolverine: MIT-licensed alternative with integration options including Marten.
5. No broker: status column plus a background job; simplest operationally, but less useful for the messaging/saga learning objective.

## Decision

Keep MassTransit 8 as a conditional learning-phase choice, not an unconditional long-term dependency. Before Stage 2, compare the viable options and record the result in this ADR or a superseding ADR.

Evaluation criteria:

- Compatibility with .NET 10 and the target hosting model.
- Licence and total cost, including commercial terms.
- No known unpatched vulnerabilities that affect this project, checked against current advisories. Active vendor support is preferred but not required for MassTransit 8: using it after the recorded end of support (2026-12-31) is a deliberately accepted risk.
- Durable saga/state persistence and retry/error handling.
- PostgreSQL-based low-cost/self-hosted transport.
- Azure Service Bus support for the learning deployment.
- Outbox/inbox behaviour and transactional guarantees.
- Testability with PostgreSQL Testcontainers and deterministic saga tests.
- Portability: avoid Service Bus-only features in core workflow logic unless explicitly isolated as lab code.

If MassTransit 8 does not meet these criteria, run a focused comparison with Wolverine and any sufficiently mature compatible alternative. Do not adopt OpenTransit solely because it is a fork; verify release and maintenance evidence first. A 1–2 day Wolverine spike may be used if it still answers a real selection question.

If MassTransit is selected, use Azure Service Bus during the learning phase and verify the PostgreSQL SQL transport for low-cost hosting. CI must exercise the portable transport; do not rely exclusively on Service Bus-specific behaviour in application logic.

## Consequences

The decision preserves the opportunity to learn saga-based messaging while explicitly acknowledging dependency and support risk. It adds a review task before Stage 2. If MassTransit 8 is kept, its version is pinned and CI checks dependencies for known vulnerabilities; an unpatched vulnerability that affects the project triggers migration to an alternative. Marten events do not automatically pass through a MassTransit outbox; if event sourcing is retained, the MealPlanning-to-bus hand-off needs its own explicit design, idempotency strategy and tests.

## Revisit criteria

Mandatory review before Stage 2 starts (planned 2027-03-08), or earlier if licensing, support, security or .NET compatibility changes. The selected transport must support the core import workflow without coupling domain modules to Azure Service Bus.
