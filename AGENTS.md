# AGENTS.md

Repositório: https://github.com/Dev-Raiam/software-factory (branch padrão `main`).

## Objetivo

API .NET `Irrigacao.Api`, do contexto de negócio Irrigação, especificada no
`docs/prd/PRD-IRR-0001_Proposta-Formalizacao-D193.md`. O trabalho está dividido
nas issues #7 a #20; a ordem, as dependências e a rastreabilidade de cada FUN e
RN estão em `docs/plano-irrigacao.md`. A API cobre as regras com efeito em dados
e operações; o comportamento de tela fica no aplicativo.

## Estado do projeto

A solução `Irrigacao.slnx` (.NET 10 / C#) tem a API ASP.NET Core em `src/` e os
projetos de teste em `tests/`. A API ainda não tem nenhuma feature: expõe
`/health/live`, `/health/ready` e o documento OpenAPI em `/openapi/v1.json`, o
tratador único de exceções e a configuração obrigatória `Service:Name`, validada
na inicialização. As pastas de `src/` seguem o Princípio III da constituição:
`Program.cs`, `Setup/` (`ApiConfig`, `OpenApiConfig`), `Features/` (vazia),
`Domain/` (vazia) e `Infra/`, com os mecanismos técnicos que toda feature usa
(ADR-0001, `docs/adr/0001-mecanismos-tecnicos-proprios-em-infra.md`):

- `Infra/Mediator/`: `Command`, `Query`, `QueryFilter` (paginação `pagina` e
  `tamanhoPagina`, padrão 20, máximo 100), `ICommandHandler<>`, `IQueryHandler<>`,
  `CommandHandler` e `QueryHandler` (com `AddError`), `IMediator`, o controller
  base `MediatorController` e `AddMediator(assembly)`, que registra os handlers
  por varredura.
- `Infra/Results/`: `ResponseResult` e a conversão para HTTP (200, 201 com
  `Location`, 204, 400, 404, 409), além da validação na fronteira (respostas 400
  em `ValidationProblemDetails`, chaves em camelCase, mensagens em português).
- `Infra/Json/`: `ServiceJsonOptions`, a fonte única das opções de
  `System.Text.Json`, e `JsonTypeAllowList`, a lista fechada de `$type`.
- `Infra/OpenApi/`: a regra de nomes de schema (`Request.<Feature>.<CasoDeUso>`,
  `Response.<Feature>.<Variação>`) e o transformador que publica o `[Description]`
  dos endpoints.
- `Infra/Versioning/`: versionamento por segmento de URL (`v{version:apiVersion}`).
- `Infra/Integrations/`: as integrações com os contextos que a Irrigação só
  consulta (ADR-0002), descritas abaixo.
- `Infra/Configuration/` e `Infra/Errors/`: as opções do serviço e o tratador de
  exceções.

`src/Infra/Integrations/` tem as interfaces e os clientes HTTP dos contextos que a
Irrigação só consulta (Automação, Setores, Filtros de retenção e Filtros de
segurança), com contratos provisórios e o pipeline de resiliência único
(ADR-0002). Cada um lê a seção `Integrations:<Contexto>` (`BaseUrl` obrigatória,
`TotalTimeout`, `AttemptTimeout`, `MaxRetryAttempts`, `RetryBaseDelay`), validada
na inicialização: o serviço não sobe sem as quatro URLs. As URLs provisórias
locais ficam só em `src/appsettings.Development.json`; em outro ambiente, vêm da
configuração ou de variáveis de ambiente (`Integrations__Setores__BaseUrl`).

Além do código, o repositório tem a software factory (`.claude/` e `factory/`) e
os padrões do serviço em `docs/`.

O `factory/checks.sh` ainda detecta a stack e, ao achar o `.slnx`, roda
`dotnet build --nologo -warnaserror` e `dotnet test --nologo --no-build`. Trocar
essa detecção pelos comandos explícitos cabe a uma pessoa, porque o arquivo é
protegido (`protected_paths` em `factory/config.json`).

## Caminhos importantes

- `Irrigacao.slnx`: a solução, na raiz; `global.json`, `Directory.Build.props`,
  `.editorconfig` e `.config/dotnet-tools.json` configuram SDK, build e formatação.
- `src/`: o projeto da API, `src/Irrigacao.Api.csproj`.
- `src/Infra/Integrations/`: as integrações com outros contextos, registradas por
  `AddIntegrations()` em `src/Setup/ApiConfig.cs`; configuração em
  `Integrations:*`, com as URLs locais em `src/appsettings.Development.json`.
- `tests/Irrigacao.Arquitetura.Tests/`: testes de arquitetura (NetArchTest), do
  espelhamento de namespace, da ausência de comentários (Roslyn), de classes
  agregadoras de handlers e de modelos de resposta fora de `Response/`.
- `tests/Irrigacao.Infra.Tests/`: testes dos mecanismos de `src/Infra/` sem HTTP
  (varredura de handlers, `ResponseResult`, paginação, lista de `$type`, nomes de
  schema).
- `tests/Irrigacao.Integracao.Tests/`: testes do host HTTP com
  `WebApplicationFactory<Program>`; em `Integrations/`, os testes das integrações
  e, em `Integrations/Fakes/`, os fakes das quatro interfaces.
- `tests/Irrigacao.Integracao.Tests/Features/Exemplo/`: a feature de exemplo, só
  de teste, carregada pelo `ExemploApiFactory`. É a referência de como escrever um
  caso de uso (`Controller.cs`, `Commands/`, `Queries/`, `Response/`) e não entra
  no `Irrigacao.Api`.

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

- .NET SDK 10 ou mais novo: o `global.json` fixa a 10.0.100 com
  `rollForward: latestMajor` e aceita a SDK mais nova instalada. Os testes rodam
  no runtime do .NET 10.
- `dotnet restore` e `dotnet tool restore` (instala o CSharpier local).
- Requisitos da fábrica: `git`, `gh` autenticado, Python 3.10+ e Claude Code.
  No Windows, os scripts rodam pelo Git Bash.

## Servidor de desenvolvimento

`ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Irrigacao.Api.csproj --urls http://localhost:<porta>`,
por exemplo `--urls http://localhost:5100` (a fábrica reserva portas a partir de
5100, de 10 em 10, por job). O ambiente Development carrega as URLs provisórias de
`src/appsettings.Development.json`; sem elas, o serviço não sobe. `GET
/health/live` responde 200 quando a API está no ar.

## Validação

- `dotnet build -warnaserror`: compila a solução; um aviso ou um arquivo fora do
  formato do CSharpier (`CSharpier_Check`) quebra o build.
- `dotnet test`: roda os testes de arquitetura e de integração.
- `dotnet csharpier format .`: formata o código antes do build.
- `bash factory/checks.sh`: o comando da fábrica, que roda o build e os testes.

## Software factory

`/factory run` builds every open GitHub issue labeled `factory` through
intake → spec → build → gate → review → approve, one PR per issue. State is in
`factory/jobs/` (gitignored); `factory/bin/job` is its only writer. Checks:
`factory/checks.sh`. Dashboard: `cd factory && python3 -m http.server`, then
open http://localhost:8000/dashboard.html.

Each job works in its own git worktree, a full checkout of the repo at
`.worktrees/<job-id>` (gitignored). A tool run from the repo root that doesn't
read `.gitignore` sees those copies too; exclude `.worktrees/` in its config.
