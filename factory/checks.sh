#!/usr/bin/env bash
# The repo's checks. Exit 0 only when the branch is fit to review.
#
# The gate runs this script from the main checkout with the job's worktree as
# the working directory. Keep it fast, deterministic and non-interactive: no
# watch modes, no prompts, nothing that rewrites files.
#
# This repo has no application code yet, so the checks detect the stack. Once
# the project settles on one, replace the detection with its explicit commands.
set -euo pipefail

ran=0

if [[ -f package.json ]]; then
  ran=1
  if [[ -f package-lock.json ]]; then npm ci --prefer-offline --no-audit --no-fund; else npm install --no-audit --no-fund; fi
  for s in lint typecheck test build; do
    if node -e "process.exit(require('./package.json').scripts?.['$s'] ? 0 : 1)"; then
      if [[ $s == test ]]; then CI=1 npm run test; else npm run "$s"; fi
    fi
  done
fi

if [[ -f pyproject.toml || -f requirements.txt ]]; then
  ran=1
  py=$(command -v python3 || command -v python)
  [[ -f requirements.txt ]] && "$py" -m pip install -q -r requirements.txt
  if [[ -d tests || -d test ]]; then "$py" -m pytest -q; fi
fi

if [[ -f go.mod ]]; then
  ran=1
  go vet ./...
  go test ./...
fi

if compgen -G "*.slnx" >/dev/null || compgen -G "*.sln" >/dev/null || compgen -G "*.csproj" >/dev/null || compgen -G "src/*.csproj" >/dev/null || compgen -G "src/**/*.csproj" >/dev/null; then
  ran=1
  dotnet build --nologo -warnaserror
  dotnet test --nologo --no-build
fi

if [[ $ran -eq 0 ]]; then
  echo "factory/checks.sh: no application code yet (no package.json, pyproject.toml, go.mod, .slnx or .sln); nothing to check." >&2
fi
