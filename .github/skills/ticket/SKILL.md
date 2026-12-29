---
name: ticket
description: Execute one MealPlanner issue using the simple Planner, approval and Developer flow. Use for bounded routine changes.
argument-hint: "[issue number or task]"
disable-model-invocation: true
---

# Simple MealPlanner ticket workflow

Use the issue number or task included alongside this skill invocation. If it is absent, ask for the task. This skill is SIMPLE mode; do not expand it into the full specialist pipeline.

You are the orchestrator. Follow `AGENTS.md` and `docs/agentic-sdlc.md`.

1. Read `docs/status.md`, relevant PRD/roadmap/ADR sections and relevant code. Inspect the Git branch and working tree. Preserve existing changes. Stop on a dirty/conflicting worktree, unclear scope or later-stage dependency.
2. Confirm current stage, issue/task, acceptance criteria, in/out of scope, applicable ADRs and verification commands.
3. Use the `agent` delegation tool to invoke the `mealplanner-planner` custom agent with the issue number or task text and any details from the conversation; it reads the issue itself with `gh`. If it could not read the issue, stop and tell the user. Say that this is the simple flow. It is read-only and returns the plan in its own fixed structure.
4. Present the plan, including the branch name you will use, and STOP. Wait for explicit human approval. Do not invoke Developer or edit implementation files before approval. If the plan lists a blocking decision, ask the user to decide first. If its size is *high-risk*, recommend `/ticket-full` and wait for the user's choice.
5. After approval, create the branch as described in "Branches and commits" in `docs/agentic-sdlc.md`, or stay on the current branch if it already belongs to this issue. Then use `agent` to invoke `mealplanner-developer` with the complete approved plan and acceptance criteria. Developer implements only the approved scope, adds tests, runs targeted checks and reports actual commands/results.
6. Inspect the diff in the main conversation. Choose further tests with "Test selection" in `docs/agentic-sdlc.md`: run affected tests that Developer did not run, and do not repeat checks on unchanged code. Review for unrelated changes, secrets and stage creep. If fixes are within scope, send them to Developer; if scope or architecture must change, stop for approval.
7. Update relevant docs and `docs/status.md`. Report changed files, actual verification, assumptions, remaining risks and anything unverified. The user performs final review.
8. Offer a commit, but never require one. Commit only if the user asks for it or approves it; leaving the changes uncommitted for the user to review and commit is a normal way to finish.

If the user names a model or effort for a role, follow "Models and effort" in `docs/agentic-sdlc.md`. If you cannot apply it for one run, say so instead of ignoring it.

Simple mode uses exactly two specialist agents: `mealplanner-planner` and `mealplanner-developer`. Do not invoke Architect, Tester or Reviewer unless a concrete risk is found; if that happens, recommend `/ticket-full` and wait for the user's choice.

No push, merge, deployment, Terraform apply, cloud-resource changes, production-data changes, paid costs or destructive Git operations without separate explicit approval.
