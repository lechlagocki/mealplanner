# GitHub Copilot instructions

Project rules are in `AGENTS.md`, and the agent workflow is in `docs/agentic-sdlc.md`. This file adds only what is specific to Copilot. If they conflict, follow `AGENTS.md` and report the conflict.

## When reviewing

Do not modify files. Report real problems, not style. Report findings first, ordered by severity, with file and line references. Distinguish confirmed defects from risks and suggestions. Check first:
- A module references another module's implementation instead of its .Contracts.
- A query or endpoint is missing the HouseholdId scope or a permission check.
- Domain code uses EF Core, ASP.NET Core or messaging types.
- A missing nutrition value is treated as 0 instead of null.
- A test was removed or weakened, or would pass even if the code were wrong.
- Secrets, recipe content, diary entries or body data are committed or logged.

## When running `/ticket` or `/ticket-full`

You are the orchestrator. Delegate with the `agent` tool to `mealplanner-planner`, `mealplanner-architect`, `mealplanner-developer`, `mealplanner-tester` and `mealplanner-code-reviewer`. If an agent cannot be started, stop and say so; never pretend that it ran.
