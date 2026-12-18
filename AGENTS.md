# AGENTS.md

Repositório: https://github.com/Dev-Raiam/software-factory (branch padrão `main`).

## Objetivo

Site web público de informações e novidades de tecnologia da atualidade, com
design no estilo Visual Studio (tema escuro de editor, barras laterais, abas,
detalhes em fonte monoespaçada).

## Estado do projeto

O repositório ainda não tem código de aplicação. Por enquanto ele contém só a
software factory (`.claude/` e `factory/`). Quando o projeto ganhar uma stack,
atualize as seções abaixo e troque a detecção automática de `factory/checks.sh`
pelos comandos explícitos.

## Setup de um checkout novo

- Não há dependências nem arquivos de ambiente ainda.
- Requisitos da fábrica: `git`, `gh` autenticado, Python 3.10+ e Claude Code.
  No Windows, os scripts rodam pelo Git Bash.

## Servidor de desenvolvimento

Não há. Quando houver, documente aqui como iniciá-lo numa porta dada
(a fábrica reserva portas a partir de 5100, de 10 em 10, por job).

## Validação

`bash factory/checks.sh` — detecta a stack (Node, Python, Go ou .NET) e roda
lint, typecheck, testes e build que existirem. Sem código, termina com 0.

## Software factory

`/factory run` builds every open GitHub issue labeled `factory` through
intake → spec → build → gate → review → approve, one PR per issue. State is in
`factory/jobs/` (gitignored); `factory/bin/job` is its only writer. Checks:
`factory/checks.sh`. Dashboard: `cd factory && python3 -m http.server`, then
open http://localhost:8000/dashboard.html.

Each job works in its own git worktree, a full checkout of the repo at
`.worktrees/<job-id>` (gitignored). A tool run from the repo root that doesn't
read `.gitignore` sees those copies too; exclude `.worktrees/` in its config.
