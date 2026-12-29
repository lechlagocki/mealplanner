// PreToolUse hook for the planner subagent: allows only read-only GitHub CLI lookups.
// The planner reads issue text, which anyone can write in a public repository, so its shell must not do more.
// Exit code 2 blocks the call and returns stderr to the agent.
import { readFileSync } from 'node:fs';

const allowed = /^gh (issue (view|list|status)|pr (view|list))( [\w\-=,.:/#@"' ]*)?$/;

let command;
try {
  command = JSON.parse(readFileSync(0, 'utf8')).tool_input.command;
} catch {
  command = undefined;
}

if (typeof command !== 'string' || !allowed.test(command.trim())) {
  console.error(
    'Blocked: the planner may run only "gh issue view|list|status" and "gh pr view|list", one plain command at a time, ' +
      'without pipes, redirects or --jq expressions. Use Read, Grep and Glob for repository files.',
  );
  process.exit(2);
}
