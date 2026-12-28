# 0010. Module internal structure: inward dependencies, layers as folders

- **Status:** Accepted
- **Date:** 2026-12-27
- **Related:** ADRs 0001 and 0009; AGENTS.md architecture rules

## Context

ADR 0001 defines boundaries between modules but not the structure inside one. Without a rule, business logic can end up in endpoints, or every module can grow into several layered projects. There are four modules, a handful of users and one developer. Nutrition and portion calculations must stay deterministic and testable without infrastructure.

## Options considered

1. No internal rule. Simplest, but domain logic easily mixes with EF Core and HTTP code.
2. Full onion architecture: separate Domain, Application and Infrastructure projects per module, with repositories. Enforced by the compiler, but adds many projects and mapping code.
3. One project per module with `Domain`, `Features` and `Infrastructure` folders and an inward dependency rule.

## Decision

Choose option 3.

- `Domain` depends on no other layer and on no framework package. Architecture tests enforce this.
- `Features` holds vertical slices and replaces separate Application and Presentation layers: one folder per use case with its command or query, handler, validator and endpoint or consumer.
- Handlers contain no HTTP or messaging types; endpoints and consumers translate to and from them. The same handler can then serve an endpoint, a consumer or an MCP tool.
- Handlers are plain classes without a mediator library; MediatR 13+ is commercially licensed and is not needed here.
- Handlers use the module's `DbContext` directly. This is a deliberate departure from strict onion: `DbContext` already acts as a unit of work, and a repository would mostly wrap it.
- Interfaces exist only for external services (AI, object storage), where replacement and testing need them.
- Simple CRUD modules may omit `Domain`.

## Consequences

Fewer projects and less mapping. A change to one use case usually stays in one folder. Folder boundaries are checked by tests, not by the compiler. Handlers are coupled to EF Core, so they are tested with real PostgreSQL (Testcontainers), while `Domain` is unit tested. If a module's domain grows, `Domain` can be extracted into its own project without changing other modules. Higher load alone would not change this decision.

## Revisit criteria

Revisit if a module's domain logic outgrows one folder, if architecture tests repeatedly miss boundary violations, or if persistence must be replaced independently of the handlers.
