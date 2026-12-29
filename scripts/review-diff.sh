#!/usr/bin/env bash
# Writes every change on this branch, including uncommitted and new files, to one file for reviewers without a shell.
# The checksum changes when any of that content changes, so it also shows whether a read-only step edited files.
# Files ignored by Git, such as .env and evals/private/, are never included, so changes to them are not detected.
# Uses a temporary index: the real index, the working tree and the branch stay as they are.
set -euo pipefail
cd "$(dirname "$0")/.."

output=artifacts/review/changes.diff
base_ref="${1:-origin/main}"
base="$(git merge-base "$base_ref" HEAD)"

# A file can have a staged change that the working tree no longer shows, although "git commit" would include it.
# Untracked files count too: a file can be staged as deleted and exist again. Renames are split into both paths.
staged_differs="$(comm -12 \
  <(git diff --cached --name-only --no-renames | sort -u) \
  <({ git diff --name-only --no-renames; git ls-files --others --exclude-standard; } | sort -u))"

temporary_index="$(mktemp)"
trap 'rm -f "$temporary_index"' EXIT
mkdir -p "$(dirname "$output")"
staged_diff=""
if [[ -n "$staged_differs" ]]; then
  staged_diff="$(git diff --cached --no-ext-diff --no-color "$base")"
fi

cp "$(git rev-parse --git-path index)" "$temporary_index"
export GIT_INDEX_FILE="$temporary_index"
git -c core.safecrlf=false add --all
git diff --cached --no-ext-diff --no-color "$base" > "$output"
if [[ -n "$staged_differs" ]]; then
  printf '\n===== STAGED VERSION: differs from the working tree above, and is what "git commit" would record =====\n%s\n' "$staged_diff" >> "$output"
  printf 'Warning: staged and working-tree versions differ, so both are in the diff file:\n%s\n\n' "$staged_differs"
fi

git diff --cached --no-ext-diff --stat=120 "$base"
echo "Base:     $base ($base_ref)"
echo "Diff:     $output"
echo "Checksum: $(git hash-object --no-filters "$output")"
