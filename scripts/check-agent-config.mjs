// Checks the agent, skill, hook and settings files that the agent workflow depends on. No packages needed.
// Run it from anywhere: node scripts/check-agent-config.mjs
// It checks files and guard scripts only. It cannot show that Claude Code or Copilot loads them or runs the hooks;
// see "Validation checklist" in docs/agentic-sdlc-usage.md for that.
import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { isAllowedLookup } from './issue-lookup-rule.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const problems = [];
const report = (file, message) => problems.push(`${file}: ${message}`);
const read = (file) => readFileSync(join(root, file), 'utf8');
const list = (folder) => readdirSync(join(root, folder)).sort();
const sameItems = (a, b) => JSON.stringify([...a].sort()) === JSON.stringify([...b].sort());

// What each role may do. A change here is a change of permissions: update docs/agentic-sdlc.md as well.
const roles = {
  planner: { edit: false, run: 'lookups' },
  architect: { edit: false, run: 'lookups' },
  developer: { edit: true, run: 'any' },
  tester: { edit: false, run: 'any' },
  'code-reviewer': { edit: false, run: 'none' },
};
const efforts = ['low', 'medium', 'high', 'xhigh', 'max'];

const providers = {
  claude: {
    agents: '.claude/agents',
    skills: '.claude/skills',
    extension: '.md',
    agentName: (role) => role,
    effortField: 'effort',
    fields: ['name', 'description', 'tools', 'model', 'effort'],
    tools: ({ edit, run }) => ['Read', 'Grep', 'Glob', ...(edit ? ['Edit', 'Write'] : []), ...(run === 'none' ? [] : ['Bash'])],
    toolList: (value) => (typeof value === 'string' ? value.split(', ') : []),
    validModel: (value) => ['opus', 'sonnet', 'haiku'].includes(value),
    guard: '.claude/hooks/issue-lookup-guard.mjs',
    hooks: `  PreToolUse:
    - matcher: "Bash"
      hooks:
        - type: command
          command: node
          args: ["\${CLAUDE_PROJECT_DIR}/.claude/hooks/issue-lookup-guard.mjs"]
          onFailure: block`,
  },
  copilot: {
    agents: '.github/agents',
    skills: '.github/skills',
    extension: '.agent.md',
    agentName: (role) => `mealplanner-${role}`,
    effortField: 'reasoning-effort',
    fields: ['name', 'description', 'tools', 'model', 'reasoning-effort', 'user-invocable'],
    tools: ({ edit, run }) => ['read', 'search', ...(edit ? ['edit'] : []), ...(run === 'none' ? [] : ['execute'])],
    toolList: (value) => (Array.isArray(value) ? value : []),
    validModel: (value) => Array.isArray(value) && value.length > 0 && value.every((id) => /^[a-z0-9][a-z0-9.-]*$/.test(id)),
    guard: '.github/hooks/issue-lookup-guard.mjs',
    hooks: `  preToolUse:
    - type: command
      matcher: 'bash|powershell'
      command: node .github/hooks/issue-lookup-guard.mjs
      timeoutSec: 30`,
  },
};

// Reads the small part of YAML these files use and rejects everything else, so that a typo is an error, not a guess.
function parseValue(text) {
  if (text === 'true' || text === 'false') return text === 'true';
  if (text.startsWith('[')) {
    if (!/^\['[^']*'(?:, '[^']*')*\]$/.test(text)) throw new Error(`unsupported list: ${text}`);
    return [...text.matchAll(/'([^']*)'/g)].map((match) => match[1]);
  }
  if (text.startsWith('"')) return JSON.parse(text);
  if (/^[\s{}\]&*!|>'%@`#,?-]/.test(text) || /: |:$| #/.test(text)) throw new Error(`needs quotes: ${text}`);
  return text;
}

function parse(file) {
  const match = /^---\n([\s\S]*?)\n---\n([\s\S]*)$/.exec(read(file));
  if (!match) throw new Error('no frontmatter between two "---" lines, or not LF line endings');
  const fields = {};
  let block;
  for (const line of match[1].split('\n')) {
    if (block && /^ +\S/.test(line)) {
      fields[block] += (fields[block] ? '\n' : '') + line;
      continue;
    }
    const entry = /^([a-z][a-z-]*):(?: (\S.*))?$/.exec(line);
    if (!entry) throw new Error(`cannot read frontmatter line: ${line}`);
    const [, key, value] = entry;
    if (key in fields) throw new Error(`"${key}" is set twice`);
    block = value === undefined ? key : undefined;
    fields[key] = value === undefined ? '' : parseValue(value);
  }
  return { fields, body: match[2] };
}

function checkFile(file, check) {
  try {
    check(parse(file));
  } catch (error) {
    report(file, error.message);
  }
}

function checkFields(file, fields, required, optional) {
  for (const key of required) if (!(key in fields)) report(file, `"${key}" is missing`);
  for (const key of Object.keys(fields)) if (![...required, ...optional].includes(key)) report(file, `unknown field "${key}"`);
  for (const key of ['name', 'description', 'argument-hint'])
    if (key in fields && (typeof fields[key] !== 'string' || !fields[key])) report(file, `"${key}" must be text`);
  for (const key of ['user-invocable', 'disable-model-invocation'])
    if (key in fields && typeof fields[key] !== 'boolean') report(file, `"${key}" must be true or false`);
}

const agents = {};
for (const [name, provider] of Object.entries(providers)) {
  const expected = Object.keys(roles).map((role) => role + provider.extension);
  if (!sameItems(list(provider.agents), expected)) report(provider.agents, `expected exactly ${expected.join(', ')}`);
  for (const [role, may] of Object.entries(roles)) {
    const file = `${provider.agents}/${role}${provider.extension}`;
    if (!existsSync(join(root, file))) continue;
    checkFile(file, ({ fields, body }) => {
      agents[`${name}:${role}`] = { effort: fields[provider.effortField], body };
      const guarded = may.run === 'lookups';
      checkFields(file, fields, [...provider.fields, ...(guarded ? ['hooks'] : [])], []);
      if (fields.name !== provider.agentName(role)) report(file, `"name" must be ${provider.agentName(role)}`);
      if (!sameItems(provider.toolList(fields.tools), provider.tools(may))) report(file, `"tools" must be ${provider.tools(may).join(', ')}`);
      if (!provider.validModel(fields.model)) report(file, '"model" is not valid');
      if (!efforts.includes(fields[provider.effortField])) report(file, `"${provider.effortField}" must be one of ${efforts.join(', ')}`);
      if (guarded && fields.hooks !== provider.hooks) report(file, `"hooks" must run ${provider.guard} exactly as defined in this script`);
      if (!body.trim()) report(file, 'instructions are missing');
    });
  }

  if (!sameItems(list(provider.skills), ['ticket', 'ticket-full'])) report(provider.skills, 'expected exactly ticket, ticket-full');
  for (const skill of list(provider.skills)) {
    const file = `${provider.skills}/${skill}/SKILL.md`;
    checkFile(file, ({ fields, body }) => {
      checkFields(file, fields, ['name', 'description', 'argument-hint'], ['disable-model-invocation']);
      if (fields.name !== skill) report(file, `"name" must be ${skill}`);
      if (skill === 'ticket' && fields['disable-model-invocation'] !== true) report(file, 'only the user may start this skill: set disable-model-invocation: true');
      for (const role of skill === 'ticket' ? ['planner', 'developer'] : Object.keys(roles))
        if (!body.includes(`\`${provider.agentName(role)}\``)) report(file, `never mentions \`${provider.agentName(role)}\``);
    });
  }
}

for (const role of Object.keys(roles)) {
  const [claude, copilot] = [agents[`claude:${role}`], agents[`copilot:${role}`]];
  if (!claude || !copilot) continue;
  if (claude.effort !== copilot.effort) report(role, 'effort differs between Claude Code and Copilot');
  if (roles[role].run === 'lookups' && claude.body !== copilot.body) report(role, 'instructions differ between Claude Code and Copilot');
}

// Every agent name and repository path mentioned in these files must exist.
const texts = [
  ...Object.values(providers).flatMap(({ agents: folder }) => list(folder).map((file) => `${folder}/${file}`)),
  ...Object.values(providers).flatMap(({ skills }) => list(skills).map((skill) => `${skills}/${skill}/SKILL.md`)),
  '.github/copilot-instructions.md',
  'docs/agentic-sdlc.md',
  'docs/agentic-sdlc-usage.md',
];
for (const file of texts) {
  const text = read(file);
  for (const [, role] of text.matchAll(/`mealplanner-([a-z-]+)`/g)) if (!roles[role]) report(file, `unknown agent mealplanner-${role}`);
  for (const [path] of text.matchAll(/(?<![\w/.])(?:docs|scripts|\.claude|\.github)\/[\w./-]*[\w/]/g))
    if (!path.includes('NNNN') && !existsSync(join(root, path))) report(file, `${path} does not exist`);
}

try {
  const ask = JSON.parse(read('.claude/settings.json')).permissions.ask;
  for (const shell of ['Bash', 'PowerShell'])
    for (const command of ['git push *', 'gh pr merge *', 'terraform apply *', 'terraform destroy *'])
      if (!ask.includes(`${shell}(${command})`)) report('.claude/settings.json', `permissions.ask must contain ${shell}(${command})`);
} catch (error) {
  report('.claude/settings.json', error.message);
}

const lookups = [
  'gh issue view 42 --json number,title,state,author,labels,body,comments',
  'gh issue list --state open --search "is:open label:bug"',
  'gh issue status',
  'gh pr view https://github.com/owner/repo/pull/7 --comments',
];
const forbidden = [
  '',
  'git status',
  'gh api repos/owner/repo',
  'gh issue close 42',
  'gh pr merge 7',
  'gh issue view 42 --jq env',
  'gh issue view 42 --web',
  'gh issue view 42; cat .env',
  'gh issue view 42 && git push',
  'gh issue view 42 | sh',
  'gh issue view 42 > notes.txt',
  'gh issue view 42\ngit push',
  'gh issue view $(whoami)',
  'gh issue list --search "$env:GH_TOKEN"',
  'gh issue list --search "`whoami`"',
];
for (const command of lookups) if (!isAllowedLookup(command)) report('scripts/issue-lookup-rule.mjs', `should allow: ${command}`);
for (const command of forbidden) if (isAllowedLookup(command)) report('scripts/issue-lookup-rule.mjs', `should block: ${command}`);

// The rule is tested above; these runs test how each hook reads its input and reports its decision.
const run = (guard, input) => spawnSync(process.execPath, [join(root, guard)], { input, encoding: 'utf8', timeout: 10_000 });
function expectDecision(guard, input, isBlocked, expected) {
  const result = run(guard, typeof input === 'string' ? input : JSON.stringify(input));
  let blocked;
  try {
    blocked = isBlocked(result);
  } catch {
    blocked = undefined;
  }
  if (blocked !== expected) report(guard, `should ${expected ? 'block' : 'allow'} this input: ${JSON.stringify(input)}`);
}
const claudeBlocked = ({ status }) => (status === 2 ? true : status === 0 ? false : undefined);
const copilotBlocked = ({ status, stdout }) => (status === 0 ? JSON.parse(stdout).permissionDecision === 'deny' : undefined);
for (const [command, blocked] of [[lookups[0], false], ['git status', true]]) {
  expectDecision(providers.claude.guard, { tool_input: { command } }, claudeBlocked, blocked);
  expectDecision(providers.copilot.guard, { toolName: 'powershell', toolArgs: { command } }, copilotBlocked, blocked);
  expectDecision(providers.copilot.guard, { toolName: 'bash', toolArgs: JSON.stringify({ command }) }, copilotBlocked, blocked);
}
for (const input of ['', 'not json', {}]) {
  expectDecision(providers.claude.guard, input, claudeBlocked, true);
  expectDecision(providers.copilot.guard, input, copilotBlocked, true);
}

if (problems.length) {
  console.error(`Agent configuration: ${problems.length} problem(s)\n- ${problems.join('\n- ')}`);
  process.exit(1);
}
console.log('Agent configuration is valid.');
