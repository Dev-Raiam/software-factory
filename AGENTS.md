# AGENTS.md

Repositório: https://github.com/Dev-Raiam/software-factory (branch padrão `main`).

## Objetivo

Site web público de informações e novidades de tecnologia da atualidade, com
design no estilo Visual Studio (tema escuro de editor, barras laterais, abas,
detalhes em fonte monoespaçada).

## Estado do projeto

O site é estático (HTML, CSS e JavaScript puros, sem framework e sem etapa de
build) e fica em `site/`: `index.html`, `styles.css`, `app.js` e os dados de
exemplo em `site/data/noticias.json`. A navegação fica em `app.js`: o Explorer
é uma árvore gerada dos dados (uma pasta por categoria, com as notícias como
arquivos) e cada notícia abre numa aba própria do editor, ao lado de uma aba
fixa com a lista da seleção atual. A software factory fica em `.claude/` e
`factory/`. Quando o projeto ganhar uma stack com ferramentas, atualize as
seções abaixo e troque a detecção automática de `factory/checks.sh` pelos
comandos explícitos.

## Setup de um checkout novo

- Nenhuma dependência: basta Python (ou qualquer servidor estático) para servir
  o site. Não há arquivos de ambiente.
- Requisitos da fábrica: `git`, `gh` autenticado, Python 3.10+ e Claude Code.
  No Windows, os scripts rodam pelo Git Bash.

## Servidor de desenvolvimento

`cd site && python -m http.server <porta>` (ex.: `5100`) e abra
`http://localhost:<porta>/`. A fábrica reserva portas a partir de 5100, de 10
em 10, por job. Abrir o `index.html` direto pelo sistema de arquivos
(`file://`) não carrega as notícias: o navegador bloqueia o `fetch` do JSON e a
página mostra só uma mensagem de erro.

## Validação

`bash factory/checks.sh` — detecta a stack (Node, Python, Go ou .NET) e roda
lint, typecheck, testes e build que existirem. O site estático não tem
`package.json` nem outro manifesto, então o script não tem o que checar e
termina com 0; valide o site servindo-o e abrindo-o no navegador.

## Software factory

`/factory run` builds every open GitHub issue labeled `factory` through
intake → spec → build → gate → review → approve, one PR per issue. State is in
`factory/jobs/` (gitignored); `factory/bin/job` is its only writer. Checks:
`factory/checks.sh`. Dashboard: `cd factory && python3 -m http.server`, then
open http://localhost:8000/dashboard.html.

Each job works in its own git worktree, a full checkout of the repo at
`.worktrees/<job-id>` (gitignored). A tool run from the repo root that doesn't
read `.gitignore` sees those copies too; exclude `.worktrees/` in its config.
