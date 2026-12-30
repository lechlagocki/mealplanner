// Copilot preToolUse hook for the Planner and Architect agents. The rule is in scripts/issue-lookup-rule.mjs.
// Copilot sends toolArgs, as an object or as JSON text, and reads the decision as JSON from stdout.
// "{}" means no decision: an allowed lookup still goes through Copilot's normal approval.
import { readFileSync } from 'node:fs';
import { blockedMessage, isAllowedLookup } from '../../scripts/issue-lookup-rule.mjs';

let command;
try {
  const { toolArgs } = JSON.parse(readFileSync(0, 'utf8'));
  command = (typeof toolArgs === 'string' ? JSON.parse(toolArgs) : toolArgs).command;
} catch {
  command = undefined;
}

const decision = isAllowedLookup(command)
  ? {}
  : { permissionDecision: 'deny', permissionDecisionReason: blockedMessage };
process.stdout.write(JSON.stringify(decision));
