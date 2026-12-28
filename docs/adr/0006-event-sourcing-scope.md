# 0006. Event-sourcing experiment limited to MealPlanning

- **Status:** Proposed; decision gate after the Stage 3 experiment
- **Date:** 2026-12-14
- **Related:** PRD S4; roadmap Stage 3; ADRs 0001, 0002 and 0009

## Context

The weekly meal plan may benefit from a history of changes, and Marten is a useful .NET event-sourcing technology to learn. However, the application is small and conventional CRUD may be sufficient. Event sourcing should not be introduced across the entire application.

## Options considered

1. Conventional CRUD with an audit/history table: simplest to operate and likely sufficient for the product.
2. Event sourcing for the MealPlanning module only: provides a rebuildable history/projection model and a bounded learning exercise, but adds modelling, projection and operational complexity.
3. Event sourcing across all modules: disproportionate to the product and explicitly rejected.

## Proposed decision

Run a bounded Stage 3 experiment with Marten event sourcing only for weekly meal plans in MealPlanning. Recipes, Households, portion logging and Shopping remain conventional CRUD unless a separate ADR justifies otherwise.

Build read models as ordinary PostgreSQL tables. Define the events and projection rebuild procedure, and measure implementation effort, debugging, testability and value of the history. At the end of Stage 3, explicitly decide whether to:

- retain event sourcing in MealPlanning, or
- replace it with conventional persistence and an audit/history table if the experiment does not justify the complexity.

This ADR does not commit the project to retaining Marten in production.

## Consequences

The experiment is isolated to one module and should be removable without affecting other modules. It creates additional consistency and projection concerns during the experiment. If events need to be published through messaging, the hand-off to the bus must be designed explicitly; do not assume the MassTransit outbox automatically covers Marten events. Tests must cover projection rebuild and message hand-off where applicable.

## Revisit criteria

Decision required at the end of Stage 3, no later than 2027-05-23 under the current roadmap. Retain event sourcing only if the learning value and product behaviour justify the ongoing complexity.
