# MealPlanner AI — Product Requirements Document (PRD)

**Version:** 0.11  
**Date:** 2026-12-28  
**Status:** Working baseline  

This document defines what the product should do and how success is measured. Technical decisions belong in `docs/adr/`. The roadmap assigns delivery stages.

## 1. Problem

We mainly cook from Thermomix recipes. When ingredient quantities change, or a person eats a different portion size than the recipe specifies, it is difficult to calculate what was actually consumed.

## 2. Users and context

- A household can have any number of members, for example one person, a couple, parents with children, or several generations. The first household has two members; the product must not assume that number.
- Guests, such as family or friends, sometimes eat with the household.
- A **participant** is anyone whose consumption is tracked: a member or a guest. An account is optional for both; for example, a small child is a member without an account.
- An account has one access role: **owner**, **editor** or **limited** (ADR 0011).
- One person often cooks for everyone, but any owner or editor may cook.
- Primarily used on a laptop, occasionally on a phone.
- The repository is public as a learning/portfolio project, but the deployed application and its household data are private.

## 3. Goals

1. Add a recipe from screenshots without manually retyping its ingredients.
2. Calculate macros per serving after ingredient quantities have been changed.
3. Record what each person consumed: portions of cooked meals and food outside recipes.
4. Compare daily intake with a personal target, calculated or entered manually.
5. Plan meals for a week and generate a shopping list.
6. Provide a practical project for learning a modular monolith, messaging/sagas, AI and Azure.

## 4. Core user scenarios and acceptance criteria

### S1. Import a recipe (Stage 2)

As a user, I upload 1–4 screenshots of one recipe and receive a draft to review.

- Extract the title, serving count, ingredients (name, quantity and unit), macro values and the basis of those macro values.
- Ignore preparation instructions and ingredient photos.
- Overlapping screenshots must not duplicate ingredients.
- Missing or uncertain fields are flagged; the system must not guess.
- The recipe is created only after the user confirms the draft.
- A failed import can be retried safely.
- An unapproved draft expires after 7 days. Its associated uploaded source images must also be deleted from object storage.

### S2. Cook with ingredient changes (Stage 2)

As a user, I record that I used more, less or a different ingredient, for example, “butter +30 g”.

- The change applies to the whole dish in one cooking instance, not to one person's portion and not to the base recipe.
- The cook's changes affect the macros of everyone who eats that dish. The cook is recorded per cooking instance and can change from dish to dish.
- Correcting a cooking instance after portions were logged recalculates all portions linked to it. The user sees which participants are affected before saving.
- A text-entered change is a proposal and must be confirmed before saving.
- The calculation needs nutritional values per 100 g for every changed ingredient, including one already in the recipe. If they are not known, the user supplies them; the application may retain them for reuse.
- The cooking instance retains the recipe version and the calculation inputs or nutritional snapshot used for that cooking. Later edits to the base recipe must not silently alter historical consumption records.

### S3. Log consumption (Stage 1a)

As a user, I choose how much of a cooked meal I ate, for example, 2/3, 1 or 1.5 servings, or I add food that is not based on a recipe.

- Each participant has an independent consumption entry.
- An owner or editor can log food for any participant, including children and guests, and can log portions of one dish for several participants in one action.
- An owner or editor can add a guest with only a display name.
- Something added to one person's plate is logged as a manual entry for that person.
- One cooked dish can be eaten over several days; the remaining servings are shown.
- If the logged portions exceed the number of cooked servings, show a warning but allow saving.
- Show kcal, protein, fat and carbohydrates for the entry and the day.
- An entry for a cooked meal is associated with the relevant cooking instance/recipe version and uses the nutritional snapshot kept by that cooking instance. Editing the base recipe does not change it; correcting the cooking instance does (S2).
- Food outside recipes (for example, a restaurant meal) is entered manually with a name and macros. No recipe or cooking instance is created for it.
- If an entry has unknown values, the daily total is marked as incomplete; unknown values are not counted as zero.

### S3a. Record my own portion with a limited account (Stage 1b)

As a guest or an older child with a limited account, I record how much I ate, for example 1.5 servings, and see the macros.

- An owner or editor adds me to a cooked dish; my portion defaults to one serving and I can change it.
- I see the dish name, ingredients as cooked, per-serving macros, and my own entries and totals.
- I cannot create or edit recipes or cooked dishes, browse the recipe collection, or see other people's entries.
- A participant without an account is logged by an owner or editor (S3).

### S4. Plan and shop (Stage 3)

As a user, I plan a week and receive a shopping list.

- A dish cooked once and eaten on several days is counted once in the shopping list.
- Identical ingredients with compatible units are summed.
- Ingredients that cannot be safely normalized to a common unit are kept separate or flagged for user resolution; do not silently combine incompatible units.
- The shopping list can be viewed and checked off offline.
- Offline access is limited to the agreed shopping-list experience; do not assume the entire application works offline.

### S5. Manual recipe entry and editing (Stage 1a)

Every recipe can be created or corrected manually without AI.

- Manual entry is a first-class workflow, not an AI-only fallback.
- The user can correct recipe information and nutritional values.
- Recipe changes create a new version or otherwise preserve the previous version referenced by historical cooking/consumption records.

### S6. Daily nutrition target (Stage 1b)

As a user, I get a daily calorie and macro target from my body data and activity, or I enter my own, and see how my day compares with it.

- For the calculation I enter weight, height, birth year, formula variant (male or female), activity level, training type (general, strength or endurance) and goal (maintain, lose gradually or gain gradually).
- I can adjust the suggested protein and fat; carbohydrates follow from the remaining energy.
- I can replace the calculated target with my own values at any time. A manual target does not require body data.
- The day view shows consumed and target values, for example "1,450 of 2,100 kcal". An incomplete daily total stays marked as incomplete.
- The calculated target is labelled as an estimate, not medical or dietary advice.
- Changing a target applies from a chosen date and does not change past days.
- Body data is optional, visible only to me and can be deleted.
- For ages outside 19–78, including children, no target is calculated; a manual target can be entered.
- The target is optional. Everything else works without it.

## 5. Calculation rules (application code is authoritative; AI is not)

### 5.1. Macro basis

- If the source provides macros per serving: `whole recipe = per-serving value × serving count`.
- If the source provides macros for the whole recipe: `per serving = whole-recipe value / serving count`.
- If the source provides macros per 100 g: the total cooked/recipe weight is needed to derive whole-recipe macros. The application may estimate weight from ingredient quantities, but must label the result as approximate.
- After an ingredient change: `new per-serving macro = (original whole-recipe macro + Σ(ingredient difference in grams × ingredient macro per 100 g / 100)) / serving count`.
- All portions from one cooking instance use the same per-serving macros.
- Consumed amount: `per-serving macro × consumed-serving multiplier`.
- Missing data is `null`, never zero. Uncertain or estimated values must be labelled.
- The finished dish does not have to be weighed.

Example: 4 servings at 210 kcal each, with an additional 30 g of butter at 735 kcal/100 g, gives `(840 + 220.5) / 4 = 265.125 kcal` per serving. A 1.5-serving portion is approximately 398 kcal.

### 5.2. Units and conversions

- Nutritional reference values are normalized to a per-100-g basis.
- Preserve the quantity and unit entered or extracted from the source.
- Convert to grams only when a reliable conversion is available (for example, an explicit ingredient density or a user-confirmed gram equivalent).
- Do not assume that 1 ml equals 1 g for every ingredient.
- Do not convert pieces, teaspoons, tablespoons or other volume units to grams using an invented generic factor.
- If a conversion is unknown, request user input or leave the calculation incomplete/flagged rather than guessing.
- Shopping-list aggregation is allowed only when units are compatible or a valid conversion exists.

### 5.3. Calculation basis and data quality

- Preserve whether source nutrition refers to raw or prepared ingredients when that information is available.
- If the basis is not stated, mark it as unknown rather than assuming.
- The application calculates authoritative values deterministically and records whether a result is exact, estimated or incomplete.
- Do not present missing nutrition as zero or as a complete total.

### 5.4. Daily target estimate

- Resting energy (Mifflin-St Jeor), in kcal/day:
  - male: `10 × weight (kg) + 6.25 × height (cm) − 5 × age + 5`
  - female: `10 × weight (kg) + 6.25 × height (cm) − 5 × age − 161`
- Daily energy: `resting energy × activity level`, where the level is 1.4 (low), 1.6 (moderate), 1.8 (high) or 2.0 (very high).
- Goal: maintain ×1.0; lose gradually, 5–20% less (default 10%); gain gradually, 5–15% more (default 10%).
- A calculated target is never lower than resting energy.
- "Lose gradually" is not offered when BMI, `weight (kg) / height (m)²`, is below 18.5.
- Macros are calculated in this order: protein in grams per kg of body weight, fat as a share of energy, carbohydrates from the remaining energy. Use 4 kcal/g for protein and carbohydrates and 9 kcal/g for fat.

| Training type | Protein, maintain or gain | Protein, lose | Fat |
|---|---:|---:|---:|
| General (little or no training) | 1.0 g/kg | 1.2 g/kg | 30% |
| Strength | 1.8 g/kg | 2.0 g/kg | 30% (25% when losing) |
| Endurance, for example running | 1.5 g/kg | 1.7 g/kg | 25% |

- These are starting values. The user can change protein (0.83–2.5 g/kg) and fat (20–35%); carbohydrates adjust automatically. For any other split, use a manual target.
- Above BMI 30, protein uses the weight that corresponds to BMI 30, so the result is not inflated.
- For endurance training, also show carbohydrates in g/kg next to the guideline range for the usual training volume: 3–5 (light), 5–7 (about 1 h a day) or 6–10 (1–3 h a day). Show it as information; do not change the target automatically.
- The activity level already includes training. Do not add training calories on top of it.
- The estimate is not suitable during pregnancy or breastfeeding, or for people with a medical condition affecting nutrition. Say so next to the calculation and suggest a target from a doctor or dietitian.

Example: male, 80 kg, 180 cm, 40 years, moderate activity: resting energy is `800 + 1125 − 200 + 5 = 1730 kcal`, and maintenance is `1730 × 1.6 = 2768 kcal`.

| Case | Energy | Protein | Fat | Carbohydrates |
|---|---:|---:|---:|---:|
| General, maintain | 2768 kcal | 80 g | 92 g | 404 g |
| Strength, maintain | 2768 kcal | 144 g | 92 g | 340 g |
| Strength, lose 10% | 2491 kcal | 160 g | 69 g | 307 g |
| Endurance, maintain | 2768 kcal | 120 g | 77 g | 399 g |

Sources: Mifflin et al., 1990 (https://pubmed.ncbi.nlm.nih.gov/2305711/); EFSA reference values for energy (https://efsa.europa.eu/en/efsajournal/pub/3005). EFSA protein reference intake, 0.83 g/kg (https://www.efsa.europa.eu/en/press/news/120209) and fat, 20–35% of energy (https://www.efsa.europa.eu/en/press/news/nda100326); ISSN position stand on protein and exercise, 1.4–2.0 g/kg (https://pubmed.ncbi.nlm.nih.gov/28642676/); carbohydrate ranges for athletes (https://pmc.ncbi.nlm.nih.gov/articles/PMC6950062/table/nutrients-11-03017-t002). The exact default values within these ranges and the goal percentages are product defaults.

## 6. Out of scope for the MVP

- Downloading or scraping content from Cookidoo.
- Cooking instructions and direct Thermomix control.
- Requiring the finished dish to be weighed.
- Micronutrients and dietary/medical advice. The daily target (S6) is an estimate or the user's own value.
- Weight history, progress tracking and data from fitness devices.
- A public multi-household product (the data model still enforces household isolation).
- Automatic diet planning/optimization.
- Scaling a recipe to a different number of servings. Recipes are cooked with their original serving count; people eat more or fewer servings.
- Public registration; an owner creates accounts.
- Social features, public recipe sharing, ratings and favourites until separately defined.

## 7. Non-functional requirements

- AI models: application-level monthly spend limit, default 5 USD.
- Cloud learning environment: Azure budget alert of 17 EUR/month. This is an alert, not a guaranteed spending cap.
- During the learning phase, deploy the application on Azure services as described in ADR 0003. The PostgreSQL hosting choice and actual monthly cost must be verified before deployment.
- After the learning phase, target Docker Compose on a low-cost VPS or an old home laptop; the final host remains undecided.
- Public repository: no secrets, real copyrighted recipe screenshots/content or real food diary data.
- Back up the database and uploaded files; test restoration before using the system as the household's source of truth.
- Every protected operation must enforce authenticated household membership and role-based authorization on the server.
- Historical consumption records must remain stable when recipes are edited later.

## 8. Success measures

Use a private evaluation set of at least 10 real recipes, growing toward higher amount. The private data must not be committed to the public repository or uploaded to public CI artifacts.

Initial targets (to be validated by the first measurement):

- At least 95% of expected ingredient name, quantity and unit fields are correctly extracted.
- At least 95% of recipes have the correct serving count and macro values/basis extracted.
- Zero invented values are presented without an uncertainty marker.
- Median time to correct a typical draft is under one minute.

Measure field-level extraction accuracy separately from recipe-level success. Define the evaluation set, scoring rules and baseline before using score changes as a CI gate. Public CI uses invented samples; private real-recipe evaluation runs in a controlled private environment.

## 9. Delivery stages

0. Foundation and deployment.  
1. Identity, household participants, recipes, manual macros, portion log (1a); daily targets and limited accounts (1b).  
2. Recipe import (AI and saga), upload, worker and ingredient changes.  
3. Meal planner and shopping list; event-sourcing experiment in MealPlanning; Helm chart on a local cluster; optional AKS lab.  
4. MCP server and assistant.  
5. Ingredient-derived macros and RAG.  
6. AWS portability/import exercise and final hosting decision.

See `docs/roadmap.md` for dates, estimates and stage exit criteria.

## 10. Open product decisions

- Which long-term hosting target will be selected after the learning phase: VPS or home laptop?
- How should recipe nutrition basis (raw versus prepared) be represented when the source does not specify it?
- Which ingredient conversions should be supported initially, and which require explicit user input?
