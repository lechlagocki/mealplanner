# 0012. Daily nutrition targets and body data

- **Status:** Accepted
- **Date:** 2026-12-28
- **Related:** PRD S6 and section 5.4; roadmap Stage 1b; ADRs 0005, 0009 and 0011

## Context

A daily total is more useful next to a target. The application should estimate a person's daily calorie and macro target from body data and activity, and let people who have their own, more precise numbers enter them instead. This needs personal data that no other feature uses, so its storage and visibility must be decided explicitly.

## Options considered

1. Manual target only: simplest and stores no body data, but everyone must calculate their target elsewhere.
2. Calculated target only: convenient, but wrong for people with measured or professionally set targets.
3. Calculated target that a person can replace with a manual one: covers both cases with one target used by the rest of the application.

## Decision

Choose option 3.

### Calculation

- Deterministic, tested application code calculates the target; an AI model never does (ADR 0005).
- Resting energy uses the Mifflin-St Jeor equation, multiplied by a physical activity level of 1.4, 1.6, 1.8 or 2.0, the values used by EFSA. A goal then adjusts the result.
- Macros depend on a training type (general, strength, endurance) and the goal: protein in g per kg of body weight, fat as a share of energy, carbohydrates from the rest. A fixed percentage split was rejected because protein needs follow body weight and training, not total calories.
- The formula, activity values, goal adjustments and default macro values are defined in PRD section 5.4 and versioned in code.
- The equation was derived from people aged 19–78, so the calculation is offered only in that age range. Others, including all children, can only have a manual target.
- The result is always labelled as an estimate.

### Targets

- A target has a source (calculated or manual), daily kcal, optional macros and a start date. Changing a target creates a new one from that date; past days keep the target that applied then.
- A manual target overrides the calculation and needs no body data.
- Targets are optional. Without one, the application shows only totals.

### Body data and privacy

- The calculation needs weight, height, birth year, the formula variant (male or female), activity level, training type and goal. Only the current values are stored; weight history is out of scope.
- MealPlanning owns targets and body data, stored separately from consumption entries. Households does not store them.
- Body data can be entered and seen only by the person it describes, through their own account. Owners and editors cannot see it. The same applies to targets of people with an account.
- For a participant without an account, an owner or editor may set a manual target but cannot enter body data.
- Body data is optional, can be deleted at any time without deleting consumption entries, is never logged and is never sent to an AI model.

## Consequences

Only birth year is stored, not a full date of birth, so age can be off by one year; at the edges of the age range the calculation is refused rather than guessed. Prediction equations are inaccurate for some people, which is why a manual target is always available. Backups now contain health-related data and need the same protection as the live database.

Tests must cover the calculation with known examples, age limits, the lower limit of the target, manual override, target changes over time, and rejection of access to another person's body data by every role.

## Revisit criteria

Revisit if different targets for training and rest days, weight history, automatic adjustment from progress, or data from fitness devices is needed, or if the application is opened to the public.
