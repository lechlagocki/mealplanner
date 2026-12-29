// PreToolUse hook for the planner subagent: allows only read-only GitHub CLI lookups.
// The planner reads issue text, which anyone can write in a public repository, so its shell must not do more.
// Exit code 2 blocks the call and returns stderr to the agent.
import { readFileSync } from 'node:fs';

// Options are listed one by one: --jq, for example, can print environment variables, including tokens.
const value = String.raw`(?:"[\w\-=,.:/#@ ]*"|'[\w\-=,.:/#@ ]*'|\w[\w\-,.:/@]*)`;
const option = `--comments|--(?:json|state|limit|label|search|author|assignee|milestone)(?:=| +)${value}`;
const target = String.raw`\d+|https://github\.com/[\w.\-]+/[\w.\-]+/(?:issues|pull)/\d+`;
const allowed = new RegExp(`^gh (?:issue (?:view|list|status)|pr (?:view|list))(?: +(?:${option}|${target}))*$`);

let command;
try {
  command = JSON.parse(readFileSync(0, 'utf8')).tool_input.command;
} catch {
  command = undefined;
}

if (typeof command !== 'string' || !allowed.test(command.trim())) {
  console.error(
    'Blocked: the planner may run only "gh issue view|list|status" and "gh pr view|list", one plain command at a time, ' +
      'with a number or URL and --json, --comments, --state, --limit, --label, --search, --author, --assignee or --milestone. ' +
      'Other options, such as --jq, --template and --web, are not allowed. Use Read, Grep and Glob for repository files.',
  );
  process.exit(2);
}
