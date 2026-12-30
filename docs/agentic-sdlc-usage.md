# Using the agent workflow

How to run `/ticket` and `/ticket-full` in Claude Code and GitHub Copilot. The workflow itself, its roles and its approval gates are defined in `agentic-sdlc.md`.

## The two commands

- `/ticket [issue or task]` — Simple: Planner (developer-ready plan) -> human plan approval -> Developer -> main-agent verification and diff review. Two specialist agents.
- `/ticket-full [issue or task]` — Full: Planner (requirements and tasks) -> human plan approval -> Architect (technical design) -> Tester (test plan) -> human design approval -> Developer -> Tester (execution) -> Reviewer -> bounded corrections and re-verification. Five specialist agents.

The main chat agent is the orchestrator in both modes. The mode changes the number of independent specialist roles, not test standards or approval boundaries.

## Files

- `docs/agentic-sdlc.md`: canonical workflow, responsibilities and gates.
- `.claude/skills/` and `.claude/agents/`: Claude Code skills and subagents.
- `.claude/settings.json` and `.claude/hooks/`: approval prompts for push, merge and Terraform apply/destroy, and the read-only `gh` limit for Planner and Architect (needs Node.js).
- `.github/skills/` and `.github/agents/`: GitHub Copilot skills and custom agents.
- `.github/hooks/`: the same read-only `gh` limit for the Copilot Planner and Architect (needs Node.js).
- `scripts/check-agent-config.mjs`: checks agent, skill, hook and settings files. Run it after changing any of them.
- `.github/copilot-instructions.md`: Copilot entry point to the shared repository rules.
- `scripts/review-diff.sh`: writes the complete diff to a file for Reviewer and prints a checksum.

## Claude Code usage

1. Open Claude Code at the repository root and start a fresh session after changing these files.
2. Check that the skills appear when you type `/`; the two expected commands are `/ticket` and `/ticket-full`.
3. For an issue, invoke `/ticket 42` or `/ticket-full 42`. You can also pass a plain task description instead of an issue number.
4. Answer Planner's questions about gaps, contradictions and, in Simple, the architecture choices; it then completes the plan. If you already have an approach in mind, add it to the command, for example `/ticket 42, store categories as a separate table`.
5. Review the plan. In Full there are two approvals: first the plan, before Architect starts, then the technical design with the test plan. The workflow must stop and wait each time. Reply with explicit approval such as `Approved. Implement exactly this plan.` or request changes. You can also give your own approach, or reject the proposal and ask for a new one. If you change scope or acceptance criteria at design approval, Planner updates the plan and you approve it again before the design is updated.
6. Review the final diff and actual test output yourself. Do not approve push/merge/deployment as part of the plan approval unless you separately intend that operation.
7. Use default permission mode; do not use `--dangerously-skip-permissions` or bypass permissions for this workflow.

Claude Code expands `$ARGUMENTS` in the skill, and project subagents are stored under `.claude/agents`. You can directly inspect/invoke a specialist for troubleshooting with `@agent-planner`, `@agent-architect`, `@agent-developer`, `@agent-tester` or `@agent-code-reviewer`.

## GitHub Copilot usage (VS Code)

1. Open the repository root in VS Code. Use the **Copilot harness** and **Agent** mode, not Ask mode. The old Local harness is deprecated; use the Copilot harness.
2. Open Chat: Open Customizations and confirm that `/ticket` and `/ticket-full` are discovered under Skills and that the five MealPlanner custom agents are discovered under Agents.
3. In the main Agent session, enable the `agent` tool plus the normal `read`, `search`, `edit` and `execute` tools. The specialist profiles restrict their own tools: Reviewer can only read and search; Planner, Architect and Tester can also execute commands but not edit; Developer can edit and execute. A hook limits Planner and Architect to `gh issue view|list|status` and `gh pr view|list`, but Copilot runs it only in a trusted folder. This has not been tested in VS Code, so check it once with the validation checklist and keep reviewing their commands.
4. Invoke `/ticket` or `/ticket-full`, followed by the issue number or task description, for example `/ticket #42 implement recipe category editing`.
5. The main Copilot agent delegates to the named MealPlanner custom agents. Review each plan and explicitly approve before implementation. If the `agent` tool or a specialist profile is unavailable, stop and report it rather than pretending delegation happened.
6. Keep tool approvals enabled. Inspect terminal commands, diffs and verification results; never use bypass-approval mode for this workflow.

Planner, Architect and Developer set `user-invocable: true`, so you can also select them directly in the agent picker, for example to get only a plan, or a technical design for an existing plan. Developer then shows a short plan and waits for your approval before editing. Tester and Reviewer set `user-invocable: false` and run only through delegation, because they need the diff file and context from the orchestrator. These files use the supported `.github/agents/*.agent.md` format. The workflow does not depend on experimental handoff UI; the slash skill plus the `agent` delegation tool is the intended route.

## GitHub Copilot CLI usage

Copilot CLI uses the same `.github/skills` and `.github/agents` files. Start Copilot CLI from the repository root and choose to trust and remember the folder; without that, the command limit for Planner and Architect does not run. Confirm it discovers the two skills and custom agent profiles, then invoke `/ticket` or `/ticket-full` with an issue/task. If your installed CLI surface does not expose a needed skill or subagent tool, stop and do not claim the full pipeline was executed.

## When to use each mode

Use `/ticket` for routine, one-module work with clear acceptance criteria. Use `/ticket-full` for cross-module changes, identity/authorization, database schema/migrations, household isolation, messaging/sagas, AI import, security or ambiguous architecture. The agent may also propose or start `/ticket-full` itself for such work; see `docs/agentic-sdlc.md`. Both modes keep the user approval gate and choose tests by what the change affects.

## Change a model or effort

Each role has a default model and effort. For one Claude Code run, add the override to the command: `/ticket 42, developer on opus with xhigh effort`. In Copilot CLI, use `/subagents`. In VS Code, change the agent file. See "Models and effort" in `docs/agentic-sdlc.md` for the defaults.

## Preserve the roadmap experiment

The current roadmap intentionally delays real `/ticket` use until after two or three manually completed issues in Stage 1a. It schedules `/ticket-full` after Stage 1b, using the same issue and starting commit as the simple run. Keep that comparison so you can measure whether the additional agents actually improve outcomes.

## Validation checklist

- [ ] Claude Code discovers `/ticket` and `/ticket-full`.
- [ ] Claude Code lists the five specialist subagents.
- [ ] Copilot Agent mode discovers both skills and all specialist profiles.
- [ ] In Copilot, Planner is blocked when you ask it to run `git status`.
- [ ] Copilot main agent has the `agent` delegation tool enabled.
- [ ] A dry-run planning request invokes only Planner and makes no edits.
- [ ] An issue with a missing or contradictory requirement makes Planner stop with questions.
- [ ] In Full, Planner returns tasks without a technical design, and Architect returns a design per task.
- [ ] In Simple, Planner asks you to choose between material architecture options instead of choosing itself.
- [ ] Planner opens no source or test files, and Developer opens no unrelated modules or tests.
- [ ] In Full, Architect starts only after plan approval, and Developer only after design approval.
- [ ] No changes occur before explicit plan approval.
- [ ] A test run in Simple uses Planner and Developer only.
- [ ] A test run in Full uses Planner, Architect, Tester, Developer and Reviewer.
- [ ] Neither mode pushes, merges or deploys.
