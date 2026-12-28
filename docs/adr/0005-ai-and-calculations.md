# 0005. AI scope and deterministic calculations

- **Status:** Accepted
- **Date:** 2026-12-14
- **Related:** PRD S1–S2 and section 5; roadmap stages 1, 2 and 5; ADR 0009

## Context

Recipes are imported from Thermomix screenshots. Relevant fields are title, serving count, ingredients with quantities/units, and nutritional values with their basis (usually per serving). Preparation instructions and ingredient photos are out of scope. Users must be able to correct the result and retain control over saved data.

## Options considered

1. Let the language model extract fields and calculate nutrition: flexible, but calculations and missing values may be inconsistent or fabricated.
2. Use deterministic parsing/rules only: predictable, but brittle for varied screenshots and text notes.
3. Use AI for candidate extraction and text interpretation, validate the output, and perform authoritative calculations in application code: combines flexible extraction with deterministic business rules.

## Decision

Choose option 3.

- The model reads screenshots into a versioned, validated schema. It extracts only the fields in the PRD and flags missing/uncertain values; it must not guess.
- The model may turn a text note (for example, “butter +30 g”) into a proposed ingredient change. The user confirms the proposal before it is saved.
- Calls go through `Microsoft.Extensions.AI` (`IChatClient`). Start with a low-cost model and upgrade only if evaluation results justify it.
- All authoritative calculations are plain, tested application code: per-serving macros after changes, portion multipliers per person and shopping-list aggregation.
- Ingredient changes apply to the whole dish in one cooking instance, never to a single person's portion; the base recipe remains unchanged. The finished dish does not need to be weighed.
- Nutritional reference values use a per-100-g basis. Preserve original quantities/units. Convert to grams only when a valid conversion or user-confirmed gram equivalent exists. Do not assume a universal ml-to-g conversion or invent piece/volume weights.
- Missing values are null, not zero. Estimated and unknown values are explicitly labelled.
- The application enforces a monthly AI cost limit (default 5 USD).
- Private real-recipe evaluation data stays in `evals/private/`; public samples are invented. Private data must not appear in public CI logs or artifacts.

## Consequences

The AI component is replaceable and cannot be the source of truth for arithmetic. Extraction quality must be measured against an evaluation set, with field-level and recipe-level scoring rules. Schema, prompt or model changes trigger the applicable evaluation. User review remains part of the import flow.

## Revisit criteria

Revisit model choice, schema or cost policy when evaluation quality, latency, availability or cost misses the documented target. Revisit conversion rules as new ingredient units are required; do not introduce guessed conversion factors to improve apparent completeness.
