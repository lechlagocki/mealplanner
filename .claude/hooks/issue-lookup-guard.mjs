// Claude Code PreToolUse hook for the planner and architect subagents. The rule is in scripts/issue-lookup-rule.mjs.
// Claude Code sends tool_input; exit code 2 blocks the call and returns stderr to the agent.
import { readFileSync } from 'node:fs';
import { blockedMessage, isAllowedLookup } from '../../scripts/issue-lookup-rule.mjs';

let command;
try {
  command = JSON.parse(readFileSync(0, 'utf8')).tool_input.command;
} catch {
  command = undefined;
}

if (!isAllowedLookup(command)) {
  console.error(blockedMessage);
  process.exit(2);
}
