---
name: ticket-full
description: Execute one MealPlanner issue through the full Planner, Architect, Tester, Developer and Reviewer pipeline with explicit approval gates. Use when asked to implement a complex or high-risk change, such as cross-module, security, identity, household isolation, persistence, migration, messaging, infrastructure or AI workflow work. Not for routine changes, questions, reviews or documentation edits.
argument-hint: "[issue number or task]"
---

# Full MealPlanner ticket workflow

Use the issue number or task included alongside this skill invocation. If it is absent, ask for the task. You are the orchestrator. Follow `AGENTS.md` and `docs/agentic-sdlc.md`.

If the user names a model or effort for a role, follow "Models and effort" in `docs/agentic-sdlc.md`. If you cannot apply it for one run, say so instead of ignoring it.

If the user did not invoke this skill, follow "Starting the full flow without being asked" in `docs/agentic-sdlc.md` first.

## 1. Context

Read `docs/status.md`, relevant PRD/roadmap/ADR sections and relevant source/tests. Inspect branch and working tree; preserve user changes. Confirm acceptance criteria, stage, scope and verification. Stop on contradictions, missing material requirements, dirty worktree or future-stage dependency.

## 2. Independent planning (no edits)

1. Use the `agent` tool to delegate to `mealplanner-planner` with the issue number or task text and any details from the conversation; it reads the issue itself with `gh`. If it could not read the issue, stop and tell the user. Say that this is the full flow. It returns the plan in its own fixed structure.
2. Delegate to `mealplanner-architect` with the full plan and acceptance criteria to independently assess ADR consistency, module/data ownership, boundaries, security/isolation, portability, persistence and design risks. If it returns required changes, send them to `mealplanner-planner` once for a corrected full plan. Show the user any change the planner could not apply; do not start another round.
3. Delegate to `mealplanner-tester` in planning mode with the corrected plan to produce a test matrix mapped to acceptance criteria, including unit, integration, architecture, authorization/isolation, negative and failure-path tests as applicable.
4. Consolidate the reports and present plan, architecture findings, test matrix, assumptions, exclusions, unresolved decisions and the branch name you will use. STOP for explicit human approval. Do not invoke Developer before approval. Do not guess material decisions.

## 3. Implementation

5. After approval, create the branch as described in "Branches and commits" in `docs/agentic-sdlc.md`, or stay on the current branch if it already belongs to this issue. Then delegate to `mealplanner-developer` with the approved plan, acceptance criteria, test matrix, relevant ADRs and exclusions. It implements production code and tests, runs targeted checks and reports actual command results. It must not widen scope or make material architectural decisions.

## 4. Independent verification and review

6. Run `bash scripts/review-diff.sh`. It writes all changes, including new and deleted files, to `artifacts/review/changes.diff` and prints a checksum. Note the checksum.
7. Delegate to `mealplanner-tester` in verification mode with the diff path, plan, test matrix and the tests Developer already ran. It selects and runs the tests affected by the change, directly and transitively, and runs the full suite only where "Test selection" in `docs/agentic-sdlc.md` calls for it. It must report exact evidence, gaps and unverified items.
8. Run `bash scripts/review-diff.sh` again. If the checksum differs, Tester changed files: stop and show the user the difference.
9. Delegate to `mealplanner-code-reviewer` with the diff path, acceptance criteria and relevant ADRs. It reviews the complete diff against acceptance criteria, ADRs, stage scope, security/privacy, data integrity, module boundaries and test quality. It is read-only and returns concrete file/line findings.
10. If there are actionable findings within approved scope, send them to Developer for correction. Allow at most two correction rounds. In every round, repeat steps 6-9 in full: refresh the diff and note the checksum, have Tester rerun only the tests affected by the correction, run the script again and stop if the checksum differs, then have Reviewer recheck the affected parts of the fresh diff. If a finding needs a new requirement, scope expansion, package, architecture decision or security trade-off, stop for user approval.

## 5. Finish

11. Inspect the final diff in the main conversation. Do not repeat checks that already ran on the same code; run only what is still missing or affected by later changes. Do not claim any command passed unless its output was observed.
12. Update affected documentation and `docs/status.md`. Report the roles used, changed files, test evidence, tests deliberately left out, review findings and resolution, assumptions, remaining risks and unverified items. The user performs final review.
13. Offer a commit, but never require one. Commit only if the user asks for it or approves it; leaving the changes uncommitted for the user to review and commit is a normal way to finish.

The Tester is invoked twice: once before implementation to design the test matrix and once afterwards to verify implementation. Do not skip either phase. Keep delegation sequential where a later role depends on earlier output.

No push, merge, deployment, Terraform apply, cloud-resource changes, production-data changes, paid costs or destructive Git operations without separate explicit approval.
