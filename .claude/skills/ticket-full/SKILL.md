---
name: ticket-full
description: Execute one MealPlanner issue through the full Planner, Architect, Tester, Developer and Reviewer pipeline with approval gates. Use when asked to implement a complex or high-risk change, such as cross-module, security, identity, household isolation, persistence, migration, messaging, infrastructure or AI workflow work. Not for routine changes, questions, reviews or documentation edits.
argument-hint: "[issue number or task]"
---

# Full MealPlanner ticket workflow

Task or issue: `$ARGUMENTS`

You are the orchestrator. Follow `AGENTS.md` and `docs/agentic-sdlc.md`. This is the FULL mode. Use every specialist role below, in order, unless a documented stop condition is reached.

If the user names a model or effort for a role, pass it for that role in every call of this run; see "Models and effort" in `docs/agentic-sdlc.md`.

If the user did not invoke this skill, follow "Starting the full flow without being asked" in `docs/agentic-sdlc.md` first.

## 1. Context and preconditions

1. Read `docs/status.md`. Inspect `git status` and the current branch. Leave the PRD, roadmap, ADRs and code to the roles that need them, and pass each role only what "Context per role" in `docs/agentic-sdlc.md` lists. Do not discard existing changes.
2. Confirm the task and current stage. Stop on a dirty working tree, conflicting documents, missing material requirements or a future-stage dependency.

## 2. Pre-implementation review (read-only)

3. Delegate to `planner` with the issue number or task text and any details from the conversation, including an approach the user has already chosen; it reads the issue itself with `gh`. Say that this is the *full* flow, so the plan must be architect-ready. It checks the issue for gaps and contradictions and returns requirements, scope and tasks in its own fixed structure, without a technical design. If it could not read the issue, stop and tell the user. If its status is *needs answers*, show the user its questions with the options and recommendations and STOP. Send the answers back to `planner` together with its previous report, and continue only with a *ready* plan.

   **Plan approval (first of two):** show the user the *ready* plan as a proposal: acceptance criteria, scope, tasks, assumptions, risks and the decisions left for Architect. STOP and wait for explicit approval. Do not start `architect` or `tester` before it. The user may approve, change parts, give their own plan, or reject it and ask for a new one; show every changed plan again. After a full rejection, start a new `planner` with the user's reasons instead of continuing the old one. This approval covers what will be done. It does not allow implementation.
4. Delegate to `architect` with the issue number and the approved plan: produce the technical design for Planner's tasks, based on the issue, ADRs, project documents and existing code. It does not question the business requirements. If it reports task problems, send them to `planner` once for a corrected full plan, then have `architect` update the design once; do not start another round. A problem that changes scope or acceptance criteria, or that is still open after this round, goes to the user for a new plan approval. List every other change to the approved plan at the design approval. If the verdict is *blocked*, stop and ask the user before continuing.
5. Delegate to `tester` in planning mode with the final plan and design: produce a test matrix mapped to acceptance criteria, including unit/integration/architecture/security/negative/failure-path coverage as applicable.
6. **Design approval (second of two):** present the result as a proposal for the user to review. Show the technical design, the approved plan with any changes marked, ADR drafts, test matrix, risks, assumptions, exclusions, decisions to confirm with the Architect's recommendations, and the branch name you will use. STOP and wait for explicit human approval. Do not invoke `developer` before approval. If there is a material unresolved architecture/product decision, ask the user rather than guessing. The user may approve, change parts, give their own plan or design, or reject either one as a whole and ask for a new one. If the reply changes scope or acceptance criteria, or rejects the plan, go back to plan approval: have `planner` update or replace the plan, get it approved again, and only then have `architect` and `tester` update their work. For any other change, have `planner` or `architect` update what changed, and `tester` if the test matrix is affected, and show the result again before implementation. After a full rejection, start a new `planner` or `architect` with the user's reasons instead of continuing the old one. There is no limit on rounds the user asks for.

## 3. Implementation

7. After design approval, create the branch as described in "Branches and commits" in `docs/agentic-sdlc.md`, or stay on the current branch if it already belongs to this issue.
8. Delegate to `developer` with the final approved plan, technical design, ADR drafts and test matrix, without earlier versions or rejected options. Developer does not read the issue, so nothing it needs may be left out. Developer implements production code and tests, adds the approved ADRs, runs targeted checks, and reports exact commands/results. Do not let the developer widen scope or make material architectural decisions.

## 4. Independent verification and review

9. Run `bash scripts/review-diff.sh`. It writes all changes, including new and deleted files, to `artifacts/review/changes.diff` and prints a checksum. Note the checksum.
10. Delegate to `tester` in verification mode with the diff path, plan, design, test matrix and the commands Developer already ran with their results. It selects and runs the tests affected by the change, directly and transitively, and runs the full suite only where "Test selection" in `docs/agentic-sdlc.md` calls for it.
11. Run `bash scripts/review-diff.sh` again. If the checksum differs, Tester changed files: stop and show the user the difference.
12. Delegate to `code-reviewer` with the diff path, plan and design only, without explanations from Developer or conclusions from Tester. It must read the complete diff and surrounding code and report concrete findings with severity, file/line, failure scenario and proposed fix.
13. If findings exist within the approved scope, send them to `developer` for correction. Allow at most two correction rounds. In every round, repeat steps 9-12 in full: refresh the diff and note the checksum, have `tester` rerun only the tests affected by the correction, run the script again and stop if the checksum differs, then have `code-reviewer` recheck the affected parts of the fresh diff.
14. If a finding requires scope expansion, a new package/technology, an ADR, a product decision or a security/permission trade-off, stop and obtain explicit user approval before changing it.

## 5. Finish

15. Inspect the final diff yourself. Do not repeat checks that already ran on the same code; run only what is still missing or affected by later changes. Distinguish commands run by agents from commands you ran.
16. Update affected PRD/roadmap/ADR/AGENTS documentation only where needed and update `docs/status.md`.
17. Report plan approval, agent roles used, changes, test results, tests deliberately left out, reviewer findings and resolution, remaining risks, and anything not verified.
18. Offer a commit, but never require one. Commit only if the user asks for it or approves it; leaving the changes uncommitted for the user to review and commit is a normal way to finish. The user decides about push/PR/merge.

The Tester runs twice by design: test planning before implementation and independent test verification afterwards. Do not skip either phase. Run the roles one after another, because each uses the previous role's output.

Never push, merge, deploy, run `terraform apply`, create/delete cloud resources, alter production data, incur paid costs or perform destructive Git operations without separate explicit approval.
