# AGENTS.md

Repositório: https://github.com/Dev-Raiam/software-factory (branch padrão `main`).

## Objetivo

API .NET `Irrigacao.Api`, do contexto de negócio Irrigação, especificada no
`docs/prd/PRD-IRR-0001_Proposta-Formalizacao-D193.md`. O trabalho está dividido
nas issues #7 a #20; a ordem, as dependências e a rastreabilidade de cada FUN e
RN estão em `docs/plano-irrigacao.md`. A API cobre as regras com efeito em dados
e operações; o comportamento de tela fica no aplicativo.

## Estado do projeto

O repositório ainda não tem código de aplicação. Por enquanto ele contém a
software factory (`.claude/` e `factory/`) e os padrões do serviço em `docs/`.
A stack é .NET 10 / C#, um serviço de API ASP.NET Core. Quando o código existir,
atualize as seções abaixo e troque a detecção automática de `factory/checks.sh`
pelos comandos explícitos.

## Padrões de arquitetura e código

Leia antes de especificar, construir, revisar ou aprovar qualquer mudança:

- `docs/constituicao.md`: os princípios obrigatórios (estrutura por feature, um
  caso de uso por arquivo, features isoladas, contrato HTTP, segurança e
  isolamento por locatário, dados e eventos, testes, idioma dos nomes, sem
  comentários em código) e a verificação de conformidade que os revisores
  aplicam. A fábrica não altera esse arquivo: emendas são de uma pessoa.
- `docs/mapa-do-servico.md`: features, dados, eventos e integrações do serviço.
  Toda mudança que cria um desses itens o registra ali.
- `docs/glossario.md`: a tradução canônica de cada termo do domínio.
- `docs/adr/`: decisões de arquitetura (ADRs), no modelo `docs/adr/template.md`.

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
