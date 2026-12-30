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

Read `docs/status.md`. Leave the PRD, roadmap, ADRs and code to the roles that need them, and pass each role only what "Context per role" in `docs/agentic-sdlc.md` lists. Inspect branch and working tree; preserve user changes. Confirm the task and the current stage; Planner checks the acceptance criteria, scope and ADRs. Stop on contradictions, missing material requirements, dirty worktree or future-stage dependency.

## 2. Independent planning (no edits)

1. Use the `agent` tool to delegate to `mealplanner-planner` with the issue number or task text and any details from the conversation, including an approach the user has already chosen; it reads the issue itself with `gh`. Say that this is the *full* flow, so the plan must be architect-ready. It checks the issue for gaps and contradictions and returns requirements, scope and tasks in its own fixed structure, without a technical design. If it could not read the issue, stop and tell the user. If its status is *needs answers*, show the user its questions with the options and recommendations and STOP. Send the answers back to `mealplanner-planner` together with its previous report, and continue only with a *ready* plan.

   **Plan approval (first of two):** show the user the *ready* plan as a proposal: acceptance criteria, scope, tasks, assumptions, risks and the decisions left for Architect. STOP and wait for explicit approval. Do not start `mealplanner-architect` or `mealplanner-tester` before it. The user may approve, change parts, give their own plan, or reject it and ask for a new one; show every changed plan again. After a full rejection, start a new `mealplanner-planner` with the user's reasons instead of continuing the old one. This approval covers what will be done. It does not allow implementation.
2. Delegate to `mealplanner-architect` with the issue number and the approved plan to produce the technical design for Planner's tasks, based on the issue, ADRs, project documents and existing code. It does not question the business requirements. If it reports task problems, send them to `mealplanner-planner` once for a corrected full plan, then have `mealplanner-architect` update the design once; do not start another round. A problem that changes scope or acceptance criteria, or that is still open after this round, goes to the user for a new plan approval. List every other change to the approved plan at the design approval. If the verdict is *blocked*, stop and ask the user before continuing.
3. Delegate to `mealplanner-tester` in planning mode with the final plan and design to produce a test matrix mapped to acceptance criteria, including unit, integration, architecture, authorization/isolation, negative and failure-path tests as applicable.
4. **Design approval (second of two):** present the result as a proposal for the user to review. Show the technical design, the approved plan with any changes marked, ADR drafts, test matrix, risks, assumptions, exclusions, decisions to confirm with the Architect's recommendations, and the branch name you will use. STOP for explicit human approval. Do not invoke Developer before approval. Do not guess material decisions. The user may approve, change parts, give their own plan or design, or reject either one as a whole and ask for a new one. If the reply changes scope or acceptance criteria, or rejects the plan, go back to plan approval: have `mealplanner-planner` update or replace the plan, get it approved again, and only then have `mealplanner-architect` and `mealplanner-tester` update their work. For any other change, have `mealplanner-planner` or `mealplanner-architect` update what changed, and `mealplanner-tester` if the test matrix is affected, and show the result again before implementation. After a full rejection, start a new `mealplanner-planner` or `mealplanner-architect` with the user's reasons instead of continuing the old one. There is no limit on rounds the user asks for.

## 3. Implementation

5. After design approval, create the branch as described in "Branches and commits" in `docs/agentic-sdlc.md`, or stay on the current branch if it already belongs to this issue. Then delegate to `mealplanner-developer` with the final approved plan, technical design, ADR drafts and test matrix, without earlier versions or rejected options. Developer does not read the issue, so nothing it needs may be left out. It implements production code and tests, adds the approved ADRs, runs targeted checks and reports actual command results. It must not widen scope or make material architectural decisions.

## 4. Independent verification and review

6. Run `bash scripts/review-diff.sh`. It writes all changes, including new and deleted files, to `artifacts/review/changes.diff` and prints a checksum. Note the checksum.
7. Delegate to `mealplanner-tester` in verification mode with the diff path, plan, design, test matrix and the commands Developer already ran with their results. It selects and runs the tests affected by the change, directly and transitively, and runs the full suite only where "Test selection" in `docs/agentic-sdlc.md` calls for it. It must report exact evidence, gaps and unverified items.
8. Run `bash scripts/review-diff.sh` again. If the checksum differs, Tester changed files: stop and show the user the difference.
9. Delegate to `mealplanner-code-reviewer` with the diff path, plan and design only, without explanations from Developer or conclusions from Tester. It reviews the complete diff against acceptance criteria, the approved design, ADRs, stage scope, security/privacy, data integrity, module boundaries and test quality. It is read-only and returns concrete file/line findings.
10. If there are actionable findings within approved scope, send them to Developer for correction. Allow at most two correction rounds. In every round, repeat steps 6-9 in full: refresh the diff and note the checksum, have Tester rerun only the tests affected by the correction, run the script again and stop if the checksum differs, then have Reviewer recheck the affected parts of the fresh diff. If a finding needs a new requirement, scope expansion, package, architecture decision or security trade-off, stop for user approval.

## 5. Finish

11. Inspect the final diff in the main conversation. Do not repeat checks that already ran on the same code; run only what is still missing or affected by later changes. Do not claim any command passed unless its output was observed.
12. Update affected documentation and `docs/status.md`. Report the roles used, changed files, test evidence, tests deliberately left out, review findings and resolution, assumptions, remaining risks and unverified items. The user performs final review.
13. Offer a commit, but never require one. Commit only if the user asks for it or approves it; leaving the changes uncommitted for the user to review and commit is a normal way to finish.

The Tester is invoked twice: once before implementation to design the test matrix and once afterwards to verify implementation. Do not skip either phase. Keep delegation sequential where a later role depends on earlier output.

No push, merge, deployment, Terraform apply, cloud-resource changes, production-data changes, paid costs or destructive Git operations without separate explicit approval.
