#!/usr/bin/env bash
# Starts the Compose stack in its own project and checks liveness, readiness and data persistence.
# The project, including its volume, is removed at the end. The development project is never touched.
set -euo pipefail
cd "$(dirname "$0")/.."

project="${SMOKE_PROJECT:-mealplanner-smoke}"
if [[ "$project" != mealplanner-smoke* ]]; then
  echo "SMOKE_PROJECT must start with 'mealplanner-smoke', because this script deletes the project's volumes." >&2
  exit 2
fi

export API_HOST_PORT="${SMOKE_API_PORT:-18080}"
export POSTGRES_HOST_PORT="${SMOKE_DB_PORT:-15432}"
POSTGRES_PASSWORD="$(openssl rand -hex 24)"
export POSTGRES_PASSWORD
api="http://127.0.0.1:$API_HOST_PORT"

compose() { docker compose --file compose.yaml --project-name "$project" "$@"; }
psql() { compose exec -T postgres psql --username=mealplanner --dbname=mealplanner --no-align --tuples-only --quiet --command="$1"; }

cleanup() {
  local status=$?
  if ((status != 0)); then
    compose ps --all || true
    compose logs --tail=100 || true
  fi
  compose down --volumes --remove-orphans || true
  exit "$status"
}

fail() { echo "FAILED: $*" >&2; exit 1; }

status_of() { curl --silent --output /dev/null --max-time 10 --write-out '%{http_code}' "$api$1" || true; }

wait_for() {
  local path=$1 expected=$2 actual="" deadline=$((SECONDS + 60))
  while ((SECONDS < deadline)); do
    actual="$(status_of "$path")"
    if [[ "$actual" == "$expected" ]]; then
      echo "ok: $path returns $expected"
      return
    fi
    sleep 1
  done
  fail "$path returned '$actual' instead of $expected"
}

expect() {
  [[ "$2" == "$3" ]] || fail "$1: expected '$3', got '$2'"
  echo "ok: $1"
}

trap cleanup EXIT
compose down --volumes --remove-orphans

compose up --build --detach --wait
wait_for /health/ready 200
wait_for /health/live 200

mounts="$(docker inspect --format '{{range .Mounts}}{{.Type}} {{.Name}} {{.Destination}};{{end}}' "$(compose ps --quiet postgres)")"
expect "the named volume is the only mount" "$mounts" "volume ${project}_pgdata /var/lib/postgresql;"

psql "CREATE TABLE smoke_marker (value text); INSERT INTO smoke_marker VALUES ('kept');"
compose down
compose up --detach --wait
wait_for /health/ready 200
expect "data survives down and up" "$(psql 'SELECT value FROM smoke_marker')" "kept"

compose stop postgres
wait_for /health/ready 503
wait_for /health/live 200

echo "Compose smoke test passed."
