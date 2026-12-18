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
projetos de teste em `tests/`. A API tem a feature `Features/Irrigacoes/`, com
`GET v1/irrigacoes` (listagem paginada por agrupamento, ordenação e termo),
`GET v1/irrigacoes/existencia`, `POST v1/irrigacoes` (o caso de uso
`AdicionarIrrigacao`) e `GET v1/irrigacoes/{irrigacaoId}` (`ObterIrrigacao`, os
detalhes de uma irrigação) e `PUT v1/irrigacoes/{irrigacaoId}/identificacao`
(`AlterarIdentificacao`), e expõe
`/health/live`, `/health/ready` e o documento OpenAPI em `/openapi/v1.json`, o
tratador único de exceções e as configurações obrigatórias `Service:Name` e
`ConnectionStrings:Irrigacao`, validadas na inicialização. As pastas de `src/` seguem o Princípio III da constituição:
`Program.cs`, `Setup/` (`ApiConfig`, `OpenApiConfig` e os exemplos de entrada do
OpenAPI em `Setup/OpenApi/Examples/`), `Features/` (`Features/Irrigacoes/`), `Domain/` (o agregado
`Irrigacao` em `Domain/Entities/Irrigacao/`, com o objeto de valor `Identificacao` e o enum
`EstadoCadastral`, e em `Domain/Events/` os eventos `SolicitacaoCriacaoSetores`,
`SolicitacaoCriacaoFiltrosRetencao` e `SolicitacaoCriacaoFiltrosSeguranca`) e `Infra/`, com os mecanismos técnicos que toda feature usa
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
- `Infra/Configuration/` e `Infra/Errors/`: as opções do serviço, o tratador de
  exceções e o `SqlServerExceptionHandler` (2601/2627 → 409, 547 na remoção → 400).
- `Infra/Data/` (ADR-0004): o contexto de dados único `IrrigacaoDbContext` (SQL
  Server, Fluent API em `Mappings/`, migrações em `Migrations/`, filtro global por
  conta nas entidades `ITenant`), `IUnitOfWork<TContexto>` (o `Commit` grava estado
  e eventos numa transação), o interceptor de conta, o marcador `IAggregateRoot` e `AddIrrigacaoData()`;
  a tabela `dbo.Irrigacoes` é mapeada por `IrrigacaoMapping`.
- `Infra/Events/`: `IntegrationEvent`, a base dos eventos de integração, que o
  handler adiciona com `AddEvent` e grava com o auxiliar `Commit` do
  `CommandHandler`.
- `Infra/Outbox/`: a tabela `dbo.OutboxMessages`, o publicador em segundo plano
  (backoff exponencial) e `IOutboxTransport`, com a implementação de log até a
  escolha do broker.
- `Infra/Tenancy/`: `ITenant` (`ContaId`) e `ICurrentTenant`, a conta atual, que
  vem do token da requisição (`UserCurrentTenant`); fora de uma requisição HTTP
  autenticada, não há conta.
- `Infra/Security/`: autenticação JWT bearer (`AddSecurity()`), a política global
  (usuário autenticado com `email_verified` verdadeiro), uma política por
  funcionalidade (`Funcionalidades`, o nome da política é o código FUN), `IUser`
  (conta lida do token), as opções `ClaimTypesOptions` com os nomes das claims e o
  CORS por lista explícita de origens. Toda ação de controller declara
  `[Authorize(Policy = Funcionalidades.<Fun>)]` ou `[AllowAnonymous]` (teste de
  arquitetura); `/health/*` e `/openapi/v1.json` são anônimos.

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
  agregadoras de handlers, de modelos de resposta fora de `Response/`, de
  controllers que usam o contexto de dados e de ações sem política de autorização.
- `tests/Irrigacao.Dominio.Tests/`: testes do domínio sem HTTP (`Identificacao` e
  `Irrigacao`).
- `tests/Irrigacao.Infra.Tests/`: testes dos mecanismos de `src/Infra/` sem HTTP
  (varredura de handlers, `ResponseResult`, paginação, lista de `$type`, nomes de
  schema).
- `tests/Irrigacao.Integracao.Tests/`: testes do host HTTP com o `ApiFactory`
  (`WebApplicationFactory<Program>` com a connection string de teste) e os testes
  de banco (ADR-0003). `Dados/` tem a fixture `BancoDeTestes`, o contexto derivado
  e as entidades e o evento de amostra, só de teste; `Contrato/Snapshots/` tem os
  snapshots de contrato (`ATUALIZAR_SNAPSHOTS=1` os regrava). Em `Integrations/`,
  os testes das integrações e, em `Integrations/Fakes/`, os fakes das quatro
  interfaces.
  `Autenticacao/` tem o emissor de tokens de teste (`Tokens`, chave gerada na
  execução) e os testes de 401/403, políticas, CORS e isolamento por conta.
- `tests/Irrigacao.Integracao.Tests/Features/Exemplo/`: a feature de exemplo, só
  de teste, carregada pelo `ExemploApiFactory`. É a referência de como escrever um
  caso de uso (`Controller.cs`, `Commands/`, `Queries/`, `Response/`) e não entra
  no `Irrigacao.Api`.
- `tests/Irrigacao.Integracao.Tests/Features/RegistroDeAmostra/`: feature só de
  teste que grava e lê `RegistroDeAmostra` no `BancoDeTestes` pela conta do token,
  carregada pelo `RegistroDeAmostraApiFactory`.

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
- `dotnet restore` e `dotnet tool restore` (instala o CSharpier e o `dotnet ef`
  locais).
- SQL Server LocalDB (`MSSQLLocalDB`), usado pelos testes de banco (ADR-0003).
- Variáveis de ambiente:
  - `ConnectionStrings__Irrigacao`: a connection string da API, obrigatória para
    subir o serviço e para o `dotnet ef`; nunca é versionada. Exemplo local:
    `Server=(localdb)\MSSQLLocalDB;Database=IrrigacaoDev;Integrated Security=true;TrustServerCertificate=true`.
  - `IRRIGACAO_TESTS_SQLSERVER` (opcional): a connection string do servidor dos
    testes; sem ela, os testes usam o LocalDB.
  - `Authentication__Schemes__Bearer__*`: a validação do JWT, na seção padrão do
    `AddJwtBearer` (`Authority`, `ValidIssuer`, `ValidAudiences__0`,
    `SigningKeys__0__Issuer`, `SigningKeys__0__Value`). Nunca é versionada; sem
    ela, todo token é rejeitado.
  - `Security__ClaimTypes__ContaId` e `Security__ClaimTypes__Permissoes`: os nomes
    das claims de conta e de permissões, provisórios (padrões `conta_id` e
    `permissoes`).
  - `Cors__AllowedOrigins__<n>`: as origens permitidas no CORS; sem a lista,
    nenhuma origem é permitida.

### Migrações

Com `ConnectionStrings__Irrigacao` definida:

- Criar: `dotnet ef migrations add <Nome> --project src/Irrigacao.Api.csproj --output-dir Infra/Data/Migrations`.
  Tire do arquivo gerado os comentários e os `#pragma warning` (o teste de
  comentários e o build sem supressões quebram) e rode o CSharpier.
- Listar: `dotnet ef migrations list --project src/Irrigacao.Api.csproj`.
- Aplicar localmente: `dotnet ef database update --project src/Irrigacao.Api.csproj`.

Toda migração é expandir/migrar/contrair: compatível com a versão anterior do
serviço em execução; remover ou renomear coluna exige duas entregas.
- Requisitos da fábrica: `git`, `gh` autenticado, Python 3.10+ e Claude Code.
  No Windows, os scripts rodam pelo Git Bash.

## Servidor de desenvolvimento

`ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Irrigacao.Api.csproj --urls http://localhost:<porta>`,
por exemplo `--urls http://localhost:5100` (a fábrica reserva portas a partir de
5100, de 10 em 10, por job), com `ConnectionStrings__Irrigacao` definida. O
ambiente Development carrega as URLs provisórias de
`src/appsettings.Development.json`; sem elas, o serviço não sobe. `GET
/health/live` responde 200 quando a API está no ar.

## Validação

- `dotnet build -warnaserror`: compila a solução; um aviso ou um arquivo fora do
  formato do CSharpier (`CSharpier_Check`) quebra o build.
- `dotnet test`: roda os testes de arquitetura e de integração; os testes de
  banco precisam do LocalDB (ou de `IRRIGACAO_TESTS_SQLSERVER`) e falham sem ele.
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
