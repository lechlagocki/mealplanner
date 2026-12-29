# Roadmap

**Start:** 27 December 2026  
**Target completion:** 15 August 2027  
**Capacity assumption:** approximately 13–14 hours/week in total: 10–11 hours for the project and about 3 hours for certifications/interviews. At only 10–11 project hours per week, delivery is tight and the listed estimates leave little room for unplanned work. Dates and hours are estimates, not commitments.

| Stage | Dates | Scope | Exit criteria | Estimated effort |
|---|---|---|---|---:|
| 0 | 27 Dec–17 Jan | PRD, repository, AGENTS.md, Docker Compose, CI, Terraform, empty application in Azure Container Apps | Merge to `main` deploys through OIDC; no secrets in repository; local Compose stack starts and API readiness is verified | 25 h |
| 1a | 18 Jan–28 Feb | First usable release: login, households of any size with participants (members and guests), owner and editor accounts, versioned recipes, manual macros, portion log per participant including shared dishes and manual entries for food outside recipes, responsive phone-friendly UI, backup/restore test | Owners and editors can add/edit recipes and log portions from a phone for any participant, including those without an account; daily totals are correct; historical entries remain stable after recipe edits; household isolation tests pass; tests cover households of different sizes; backup restoration is demonstrated before real data is entered | 54 h + 5 h contingency |
| 1b | 1 Mar–7 Mar | Daily nutrition targets (calculated or manual); limited accounts for guests and older children | The day view compares totals with an optional target; body data is visible only to its owner; a limited account can set and view only its own portions | 13 h |
| 2 | 8 Mar–18 Apr | Revisit messaging decision; Aspire, upload, Blob, import saga, outbox/inbox, worker, extraction, approval, ingredient changes, evaluations, OpenTelemetry | Saga tests pass on the chosen portable transport; one trace can be followed from upload to confirmed save; prompt/schema changes are evaluated against a defined baseline; draft and source-image expiry is verified | 70 h + 8 h contingency |
| 3 | 19 Apr–23 May | Meal planner, shopping list and offline shopping-list experience; event-sourcing experiment in MealPlanning; Helm chart on a local kind cluster; optional AKS lab | Shopping-list aggregation handles compatible units; offline check-off works; if event sourcing is retained, projections are rebuildable; Helm chart deploys, upgrades and rolls back on kind, and on AKS if the optional lab is undertaken | 60 h |
| 4 | 24 May–20 Jun | MCP server, assistant, write confirmation, prompt-injection tests | Assistant can plan a week through authorized tools without bypassing permissions; write actions require confirmation | 40 h |
| 5 | 21 Jun–18 Jul | Macros from ingredients, hybrid search, small RAG with citations | Evaluation report exists and compares ingredient-derived macros with source macros; retrieved information is cited | 40 h |
| 6 | 19 Jul–15 Aug | AWS portability exercise using Terraform, README, case study, final hosting decision and migration/switch if feasible | Contract tests pass against Azure and AWS adapters where both are implemented; chosen long-term hosting is documented and deployment/restore path is verified | 40 h |

## Effort summary

- Core stage estimates: 342 hours.
- Explicit contingency: 13 hours (5 hours in Stage 1a and 8 hours in Stage 2).
- Total planned capacity including contingency: 355 hours.
- The plan is aggressive at 10–11 project hours/week. Reduce optional scope rather than skipping security, data integrity, tests or backup/restore work.

## Stage 1 releases

Stage 1 has two releases so that the application is in daily use before the extras are built. Stages 1a and 1b together take 72 hours over seven weeks, about 10 hours per week. If 1a slips, 1b may move after Stage 2; it must not delay the Stage 2 import workflow.

## Learning experiments

These experiments build hands-on experience with agentic SDLC and RAG before targeted job applications start in the second half of April 2027. They are additional to the stages above: no stage is shortened or removed to make room for them.

| When | Experiment | Done when | Estimated effort |
|---|---|---|---:|
| During Stage 1a, after two or three issues done by hand | `/ticket` simple flow: Planner -> human plan approval -> Developer (including tests) -> main-agent verification and diff check. No specialist architecture/test/reviewer chain. | One real issue is completed with it; plan approval is explicit; tests and quality gates pass; no push or merge occurs without approval. | 3–4 h |
| After Stage 1b, planned 13–14 March | `/ticket-full` role-based flow: orchestrator with Planner, Architect, Tester, Developer and Reviewer. Run one real issue through it, and run the same issue through `/ticket` from the same starting commit. | A short comparison records time, usage, defects found, test gaps, review findings and corrections needed, then decides when each mode is worth using. | 8 h |
| After Stage 2, planned for the week of 19 April | Small RAG over this repository's public docs and ADRs, using pgvector and answers with citations | 20 test questions with known answers are measured, including questions the docs cannot answer, where it must say so | 8–10 h |

- Estimated total: 19–22 hours, not included in the effort summary. With them, the plan is about 375 hours.
- Fit the experiments around the stages. If there is not enough time, move the target completion date instead of dropping a stage or an experiment.
- The RAG experiment is separate from the application code. It prepares for Stage 5 and does not replace it.

## Cut order when short on time

Moving the target completion date comes first. Use this order only if the date cannot move.

1. Stage 6 AWS portability exercise.
2. AI Search spike or other optional managed-search experiments.
3. RAG enhancements beyond the smallest useful retrieval feature.
4. Optional AKS lab in Stage 3 (the Helm chart on kind stays).

Do not cut Stage 2's core recipe-import workflow if the goal is to demonstrate reliable agentic/AI-assisted processing. Do not cut household authorization, deterministic calculations, data integrity, or backup/restore verification.

## Certifications (outside project scope)

- GH-300: target 31 January 2027.
- AI-200: target end of April 2027.
- GH-600: target end of June 2027.
- AI-103: target end of September 2027.

Certification names, availability and exam plans should be rechecked before booking. They do not change project stage acceptance criteria.
