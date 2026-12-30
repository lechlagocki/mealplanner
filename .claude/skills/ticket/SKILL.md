---
name: ticket
description: Execute one MealPlanner issue using the simple Planner -> approval -> Developer flow. Use for bounded, routine changes.
argument-hint: "[issue number or task]"
disable-model-invocation: true
---

# Simple MealPlanner ticket workflow

Task or issue: `$ARGUMENTS`

You are the orchestrator. Follow `AGENTS.md` and `docs/agentic-sdlc.md`. This skill is the SIMPLE mode; do not expand it into the full role pipeline.

1. Read `docs/status.md`. Inspect `git status` and the current branch. Leave the PRD, roadmap, ADRs and code to the roles that need them, and pass each role only what "Context per role" in `docs/agentic-sdlc.md` lists. Do not discard existing changes. Stop if the tree is dirty, the task scope is unclear, the task conflicts with docs, or it belongs to a later stage.
2. Delegate planning to the `planner` subagent. Pass the issue number or task text and any details from the conversation, including an approach the user has already chosen; `planner` reads the issue itself with `gh`. Say that this is the *simple* flow, so the plan must be developer-ready. It checks the issue for gaps and contradictions and returns the plan in its own fixed structure. If it could not read the issue, stop and tell the user. If its status is *needs answers*, show the user its questions with the options and recommendations and STOP. Send the answers back to `planner` together with its previous report, and continue only with a *ready* plan.
3. The user decides on the plan and the architecture. Present the plan as a proposal, including the decisions and proposals to confirm with their alternatives, acceptance criteria, scope, verification commands and the branch name you will use, and STOP. Wait for explicit approval. Do not invoke `developer`, create/edit implementation files or run modifying commands before approval. The user may approve it, change parts, give their own approach, or reject it and ask for a new one. If the plan changes, have `planner` update it and show it again, so that Developer gets exactly what was approved. After a full rejection, start a new `planner` with the user's reasons instead of continuing the old one. If its size is *high-risk*, recommend `/ticket-full` and wait for the user's choice.
4. After approval, create the branch as described in "Branches and commits" in `docs/agentic-sdlc.md`, or stay on the current branch if it already belongs to this issue.
5. Delegate implementation to `developer`. If the plan's size is *small*, pass `effort: medium`. Pass the complete approved plan, including acceptance criteria, implementation guidance, relevant ADRs and exclusions. Developer does not read the issue, so nothing it needs may be left out. Tell it to make only approved changes, add/update tests, run targeted checks, inspect its own diff and report exact commands and results.
6. After Developer returns, inspect the diff yourself. Choose further tests with "Test selection" in `docs/agentic-sdlc.md`: run affected tests that Developer did not run, and do not repeat checks on unchanged code. Do not claim checks passed unless you saw the result. If corrections are needed within approved scope, send them to Developer; if scope/architecture changes, stop and ask.
7. Update relevant documentation and `docs/status.md`. Summarize changed files, tests/commands and outcomes, assumptions, remaining issues and unverified items.
8. Offer a commit, but never require one. Commit only if the user asks for it or approves it; leaving the changes uncommitted for the user to review and commit is a normal way to finish.

If the user names a model or effort for a role, pass it for that role in every call of this run; see "Models and effort" in `docs/agentic-sdlc.md`.

Simple mode uses exactly two specialist roles: `planner` and `developer`. Do not invoke `architect`, `tester` or `code-reviewer`. If a concrete risk shows that the task needs them, explain why it should move to `/ticket-full` and wait for the user's choice.

Never push, merge, deploy, run `terraform apply`, create/delete cloud resources, alter production data, incur paid costs or perform destructive Git operations without separate explicit approval.
