// The only shell commands that Planner and Architect may run: read-only GitHub CLI lookups.
// They read issue text, which anyone can write in a public repository, so their shell must not do more.
// Claude Code and Copilot send and expect different data, so each has its own hook that uses this rule:
// .claude/hooks/issue-lookup-guard.mjs and .github/hooks/issue-lookup-guard.mjs.

// Options are listed one by one: --jq, for example, can print environment variables, including tokens.
// Values exclude every character with a special meaning in Bash or PowerShell.
const value = String.raw`(?:"[\w\-=,.:/#@ ]*"|'[\w\-=,.:/#@ ]*'|\w[\w\-,.:/@]*)`;
const option = `--comments|--(?:json|state|limit|label|search|author|assignee|milestone)(?:=| +)${value}`;
const target = String.raw`\d+|https://github\.com/[\w.\-]+/[\w.\-]+/(?:issues|pull)/\d+`;
const allowed = new RegExp(`^gh (?:issue (?:view|list|status)|pr (?:view|list))(?: +(?:${option}|${target}))*$`);

export const isAllowedLookup = (command) => typeof command === 'string' && allowed.test(command.trim());

export const blockedMessage =
  'Blocked: this agent may run only "gh issue view|list|status" and "gh pr view|list", one plain command at a time, ' +
  'with a number or URL and --json, --comments, --state, --limit, --label, --search, --author, --assignee or --milestone. ' +
  'Other options, such as --jq, --template and --web, are not allowed. Use the read and search tools for repository files.';
