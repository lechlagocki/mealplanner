# 0011. Household participants, access roles and shared cooking

- **Status:** Accepted
- **Date:** 2026-12-28
- **Related:** PRD sections 2 and 4 (S2–S3a); roadmap stages 1a, 1b (limited accounts) and 2; ADRs 0007 and 0009

## Context

Households differ in size and composition: one person, a couple, parents with children, several generations living together. The first household using the application has two members, but that is only its initial data, not a design assumption.

One person often cooks for everyone, and a change they make to the dish affects every portion eaten from it. This is common but not mandatory, and different people may cook. Family or friends sometimes eat with the household, and their macros should be calculable too.

Not everyone who eats needs an account. A small child is a member of the household but does not sign in, while an older child or a guest may want to record their own portion without being able to change recipes. Belonging to the household, having an account and being allowed to edit are therefore three separate things.

## Options considered

1. Every person has a user account: one concept, but children and guests must have accounts before anyone can log a meal for them.
2. A permanent "cook" role that controls the others' dishes: matches one scenario, but blocks other people from cooking and adds permissions without a need.
3. Separate the person who eats, the optional account and its access role, and record the cook on each cooking instance: supports any household composition, guests and changing cooks with little extra modelling.

## Decision

Choose option 3.

### Participants

- A **participant** is a person whose consumption is tracked in a household. The Households module owns participants.
- A participant is either a **member** (belongs to the household, whatever their age) or a **guest** (eats with it sometimes). This describes the relationship and grants no permissions.
- A household has one or more members and any number of guests. Code, tests and UI must not assume a fixed number.
- A participant needs only a display name. Family relationships are not stored, because no feature needs them. Optional body data for nutrition targets is stored separately and is private to the person (ADR 0012).
- A participant can be archived, or deleted together with their entries on request.

### Accounts and access roles

- An account is optional for members and guests. It can be linked to an existing participant at any time, so the history stays in place. Consumption entries reference the participant, never the account.
- Accounts are created by an owner; there is no public registration (ADR 0007).
- Each account has one access role:
  - **Owner:** everything an editor can do, plus managing members, accounts and roles, and deleting participants. A household has at least one owner and may have several, for example both parents.
  - **Editor:** creates and edits recipes, cooks, adds and archives guests, and logs food for any participant.
  - **Limited:** sees the dishes shared with them, including the name, ingredients as cooked and per-serving macros; sets how much of those dishes they ate; and sees their own entries and totals. Cannot create or edit recipes or cooking instances, browse the recipe collection, or see other people's entries. Suitable for guests and older children. A guest's account is always limited.
- A participant without an account is logged by an owner or editor.
- Owners and editors can see all consumption entries in their household. Each entry and each cooking-instance change records which account made it.

### Shared cooking

- An owner or editor shares a dish by adding participants to the cooking instance. This creates an entry for each of them, one serving by default. The entry can be changed by an owner or editor, or by the participant if they have an account.
- One cooking instance can be eaten over several days. Each entry has its own date, so four servings can feed two people for two days or four people on one day.
- "Cook" is a property of a cooking instance, not a role. It defaults to the participant whose account creates the instance and can be changed.
- All portions from one cooking instance share its per-serving macros. An ingredient change therefore affects every participant who eats that dish.
- If a cooking instance is corrected after portions were logged, all linked entries are recalculated, because everyone ate the same dish. This differs from editing a recipe, which never changes existing cooking instances or entries (ADR 0009).
- Something added to one person's plate is not an ingredient change; it is logged as a manual entry for that person.
- Any owner or editor may correct a cooking instance. Optimistic concurrency prevents silent overwriting of someone else's changes.

## Consequences

The model covers different household compositions, guests and changing cooks without new infrastructure. Code must not assume that a participant has an account or that the current user is the person being logged. People with limited accounts need network access to the application, which affects the final hosting choice: a private Tailscale-only setup would make guest access harder than a VPS with HTTPS.

Tests must cover households of different sizes (one, two and more members), members without accounts, the limits of the limited role, protection of the last owner, logging for another participant, recalculation of linked entries, and rejecting participants from another household. Owners and editors trust each other with the household's food diaries; a wider audience would need finer privacy rules.

## Revisit criteria

Revisit if limited accounts need more than their own portions, if a member needs a private diary, if one person must belong to several households, or if the application is opened to the public.
