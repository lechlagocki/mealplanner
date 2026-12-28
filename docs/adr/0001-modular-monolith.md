# 0001. Modular monolith with one worker

- **Status:** Accepted
- **Date:** 2026-12-14
- **Related:** PRD sections 2–3; roadmap stages 0–2; ADRs 0009 (data ownership) and 0010 (internal module structure)

## Context

The application is built for a single private household and is also a learning project aimed at senior .NET engineering interviews. It needs meaningful module boundaries without the operating cost and complexity of microservices.

## Options considered

1. Layered monolith: simplest to start, but business boundaries can blur over time.
2. Microservices: provide process isolation but add operational and deployment complexity without a current scale or team need.
3. Modular monolith with vertical modules: keeps one deployable application while enforcing code and data ownership boundaries.

## Decision

Choose option 3. Modules: Households, Recipes, MealPlanning and Shopping.

Each module has an implementation project and a `.Contracts` project. Modules may reference only other modules' Contracts; architecture tests enforce this. Each module owns its database schema. There is one separate deployable import worker from Stage 2 because it has a different load profile and waits on external AI/API calls. After the learning phase, it may run in the same process as the API if that is operationally simpler.

Modules communicate through Contracts only:

- Synchronous reads use an interface defined in the owning module's Contracts, implemented inside that module and called in-process through dependency injection. For example, MealPlanning reads a recipe version and its macros through `Recipes.Contracts`. Do not use HTTP calls between modules.
- A module never writes another module's data. The caller copies any values it must keep, such as a nutrition snapshot (ADR 0009). Asynchronous integration events are introduced from Stage 2 with the messaging decision (ADR 0002).

## Consequences

The application is inexpensive to run and easier to refactor than a set of microservices. Boundaries are enforced by tests and code review rather than process isolation. A module can potentially be extracted later through its Contracts, but extraction is not a current goal.

## Revisit criteria

Revisit only if independent deployment, scaling, fault isolation or team ownership becomes a concrete requirement.
