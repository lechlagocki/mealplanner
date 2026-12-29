#!/usr/bin/env bash
# Writes every change on this branch, including uncommitted and new files, to one file for reviewers without a shell.
# The checksum changes when any of that content changes, so it also shows whether a read-only step edited files.
# Uses a temporary index: the real index, the working tree and the branch stay as they are.
set -euo pipefail
cd "$(dirname "$0")/.."

output=artifacts/review/changes.diff
base_ref="${1:-origin/main}"
base="$(git merge-base "$base_ref" HEAD)"

temporary_index="$(mktemp)"
trap 'rm -f "$temporary_index"' EXIT
cp "$(git rev-parse --git-path index)" "$temporary_index"
export GIT_INDEX_FILE="$temporary_index"

mkdir -p "$(dirname "$output")"
git -c core.safecrlf=false add --all
git diff --cached --no-ext-diff --no-color "$base" > "$output"

git diff --cached --no-ext-diff --stat=120 "$base"
echo "Base:     $base ($base_ref)"
echo "Diff:     $output"
echo "Checksum: $(git hash-object --no-filters "$output")"
