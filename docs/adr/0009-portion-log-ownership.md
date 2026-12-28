# 0009. Portion-log and cooking-instance ownership

- **Status:** Accepted
- **Date:** 2026-12-27
- **Related:** PRD S2–S3 and section 5; roadmap stages 1–2; ADRs 0001, 0005, 0006 and 0011

## Context

The portion log was moved from Stage 3 to Stage 1 because it can work with manually entered recipe macros. The application needs a clear owner for cooking instances and consumption entries. Recipe definitions may be edited over time, but historical consumption must remain reproducible and must not silently change when a recipe is updated.

## Options considered

1. Recipes owns recipes and portion logs: keeps related data together, but mixes reusable recipe definitions with dated meal/cooking activity.
2. MealPlanning owns recipes and portion logs: centralizes meal activity, but makes the Recipes module less clearly responsible for recipe definitions.
3. Recipes owns recipe definitions and nutrition data; MealPlanning owns cooking instances and consumed portions: separates reusable content from dated meal activity while keeping module boundaries explicit.

## Decision

Choose option 3.

- Recipes owns recipe definitions, recipe versions, ingredient definitions used by recipes and source nutritional information.
- MealPlanning owns meal/cooking instances, ingredient changes applied to a particular cooking, and each participant's consumption entries.
- A cooking instance references the recipe version used when it was created and preserves the nutritional inputs or calculated macro snapshot required to keep historical results stable.
- A consumption entry always belongs to a participant (a member or a guest, ADR 0011) and a date, and has one of two sources:
  - a cooking instance, with the serving multiplier. The nutritional snapshot is kept by the cooking instance, so correcting that instance updates all linked entries (ADR 0011);
  - a manual entry for food outside recipes (for example, eating out), with a name and user-entered macros. It has no recipe or cooking instance. Unknown values stay null, not zero.
- Daily totals include both sources and indicate when values are missing.
- MealPlanning accesses recipe information through Recipes Contracts; modules do not reference one another's implementation projects.
- Use conventional persistence/CQRS for the portion log. This ADR does not make the portion log event-sourced; ADR 0006's experiment is limited to weekly plans in MealPlanning.

## Consequences

Recipe editing and meal history have distinct ownership. Historical logs remain stable when a recipe changes, but follow deliberate corrections of the cooking instance they belong to. The application must define which values are copied/snapshotted and how recipe versions are referenced; cross-module database foreign keys and joins are not introduced. Manual entries keep daily totals useful without creating artificial recipes, but there is no food database or AI estimate behind them. This adds some snapshot data but avoids coupling MealPlanning to mutable recipe implementation details.

## Revisit criteria

Revisit if product requirements introduce shared recipe ownership, imported third-party recipe updates that must propagate, or a materially different history/versioning model. Do not move portion logs into event sourcing without a separate decision and justification.
