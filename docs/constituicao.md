# Constituição: Irrigacao.Api

<!--
Origem: princípios do preset toolbox-services 1.0.0 (constituição de serviço de API), adaptados para a software
factory: sem dependência do Toolbox.Core e sem o processo do Spec Kit. Valores marcados TODO(<ASSUNTO>) ainda não
foram decididos; os agentes não cobram uma regra enquanto o valor dela for TODO.
Este arquivo é protegido (`protected_paths` em factory/config.json): a fábrica não o altera. Emendas são feitas por
uma pessoa, por pull request.
-->

`Irrigacao.Api` é o serviço do contexto de negócio Irrigação (`docs/prd/PRD-IRR-0001_Proposta-Formalizacao-D193.md`):
cadastra, consulta, altera a identificação, arquiva, restaura e remove os sistemas de irrigação da conta selecionada,
e solicita a inicialização de setores e filtros na inclusão. É dono do cadastro das irrigações. Não cuida de setores,
filtros de retenção, filtros de segurança, automação, contas nem permissões, que são contextos autônomos, e não trata
fertirrigação.

O serviço é consumido pelo aplicativo Irrigação e pelos contextos Setores, Filtros e Automação, e é o único dono dos
dados listados em `docs/mapa-do-servico.md`.

Palavras normativas: **DEVE**, **NÃO DEVE**, **PROIBIDO** e **NUNCA** são obrigatórios; o resto é orientação.

## Princípios fundamentais

### I. Um contexto de negócio, dono dos seus dados

- O serviço DEVE atender um único contexto de negócio, descrito na missão acima. Uma regra que pertence a outro
  contexto DEVE ficar no serviço dono dele.
- O serviço é o único que DEVE ler e escrever os dados próprios do Mapa do serviço. Outro serviço só acessa esses
  dados pela API ou pelos eventos publicados.
- Ler ou escrever tabelas de outro serviço é PROIBIDO em código novo. Os acessos que já existem estão em Desvios
  conhecidos, e uma mudança que toque um deles DEVE reduzi-lo, nunca ampliá-lo.
- Uma feature, tabela, evento ou integração nova DEVE entrar em `docs/mapa-do-servico.md` no mesmo pull request.

**Racional**: com um dono por dado, uma mudança de modelo afeta um serviço só, e o contrato entre serviços fica
explícito na API e nos eventos.

### II. Domínio nas features, mecanismos técnicos em `Infra/`

- Regras, entidades e conceitos de negócio DEVEM ficar no serviço, em `Domain/` e nos handlers.
- Os mecanismos técnicos DEVEM existir uma única vez, em `src/Infra/`, e ser reutilizados por todas as features, sem
  reimplementação local: mediator (`Command`, `Query`, `QueryFilter`, `CommandHandler`, `QueryHandler`, controller
  base), tipo de resultado (`ResponseResult`), unidade de trabalho (`IUnitOfWork<TContexto>`), Outbox/Inbox,
  autenticação, versionamento, documentação OpenAPI, opções de JSON e telemetria.
- O mediator é próprio do serviço, em `src/Infra/Mediator/`. Pacotes de mediator de terceiros (MediatR e similares)
  NÃO DEVEM ser usados.
- As entidades DEVEM proteger as próprias invariantes: setters privados, construtor protegido, fábricas estáticas e
  métodos de comportamento. Agregados implementam `IAggregateRoot` ou `IAggregate`, e dados de locatário implementam
  `ITenant`. Value objects são persistidos como colunas JSON.
- NÃO DEVEM ser usados: repositórios explícitos (o handler usa o contexto de dados do `IUnitOfWork<TContexto>`),
  AutoMapper (o mapeamento fica em `Projections.cs`) nem FluentValidation (a validação usa DataAnnotations,
  `Validate()` e `AddError`).

**Racional**: regra de negócio espalhada pela infraestrutura acopla o serviço; mecanismo técnico reimplementado em
cada feature diverge e envelhece de formas diferentes.

### III. Estrutura por feature, um caso de uso por arquivo

O serviço DEVE seguir esta estrutura:

| Local | Conteúdo | Pode depender de |
|---|---|---|
| `<Solução>.slnx`, `src/`, `tests/`, `docs/` | Solução na raiz; o projeto da API em `src/`; os projetos de teste em `tests/`; a documentação em `docs/` | — |
| `src/Program.cs`, `src/Setup/` | Inicialização e registros (`ApiConfig`, `OpenApiConfig`, `DependencyInjectionConfig`, `OpenApi/Examples`) | todas as pastas |
| `src/Features/<Feature>/` | Os casos de uso de uma feature (estrutura abaixo); sub-features em subpastas com a mesma estrutura | a própria feature, a raiz de `Features/`, `Domain/`, `Infra/` |
| `src/Features/*.cs` (raiz) | Só o que é genérico e usado por várias features | `Domain/`, `Infra/` |
| `src/Domain/Entities/<Agregado>/`, `src/Domain/Events/` | Entidades, value objects, enums e eventos de integração | `Infra/` só para as abstrações de base (`IAggregateRoot`, `ITenant`, evento) |
| `src/Infra/Data/` | O contexto de dados único, `Mappings/` (Fluent API), `Migrations/` e `SeedData` | `Domain/`, `Infra/` |
| `src/Infra/<Assunto>/` | Mecanismos técnicos (Princípio II) e integrações externas | `Domain/` só em `Infra/Data/`; o resto de `Infra/` não conhece o domínio |

Estrutura de uma feature ou sub-feature:

| Arquivo | Conteúdo |
|---|---|
| `Controller.cs` | Classe `<Feature>Controller`, que herda o controller base do mediator |
| `Commands/<CasoDeUso>.cs` | Um caso de uso de escrita: a classe herda `Command` e aninha `internal sealed class Handler : CommandHandler, ICommandHandler<CasoDeUso>` |
| `Queries/<CasoDeUso>.cs` | Um caso de uso de leitura: a classe herda `Query` ou `QueryFilter` e aninha `internal sealed class Handler : QueryHandler, IQueryHandler<CasoDeUso>` |
| `Projections.cs` | `internal static class <Feature>Projections`: as `Expression<Func<...>>` de projeção e os `MapTo...Response()` |
| `Validations.cs` | `internal static class <Feature>Validations`: validações usadas por mais de um comando, como métodos de extensão sobre `CommandHandler` |
| `Response/` | Os modelos de resposta da feature, no namespace `...<Feature>.Response` |

- O namespace DEVE espelhar a pasta (`<Serviço>.Api.Features.<Feature>[.<SubFeature>]`), exceto `Commands/` e
  `Queries/`, que não entram no namespace. Os arquivos de suporte não têm prefixo, mas a classe tem
  (`Controller.cs` contém `DispositivoController`).
- Classes que agregam handlers de vários casos de uso (`XxxCommandHandler`, `XxxQueryHandler`, `XxxQueries`) são
  PROIBIDAS. Um auxiliar usado por um só caso de uso é membro privado do seu `Handler`; o parâmetro de `Handle` se
  chama `request`.
- Controllers NÃO DEVEM conter regra de negócio nem acessar o contexto de dados: recebem a requisição, declaram
  autorização e documentação, enviam o comando ou a query ao mediator e devolvem o resultado.
- Toda alteração de estado DEVE passar por um comando; toda leitura, por uma query com handler. As queries DEVEM usar
  `AsNoTracking()` e as projeções de `Projections.cs`, nunca carregar entidades para mapeá-las em memória.
- Toda consulta EF DEVE ter `TagWith($"{nameof(<Raiz>)}.{nameof(<CasoDeUso>)}[.<SubConsulta>]")`, com um segmento a
  mais quando o nome do caso de uso se repete em outra feature.
- Os handlers são registrados por varredura do assembly; nenhum registro manual.
- A estrutura DEVE ser verificada por teste de arquitetura em `tests/<Serviço>.Arquitetura.Tests`, com NetArchTest,
  executado em todo build (`factory/checks.sh` roda `dotnet test`). O teste DEVE falhar quando:
  - uma pasta depender de outra fora da coluna "Pode depender de" da primeira tabela;
  - um namespace não espelhar a pasta, ou um modelo de resposta estiver fora de `Response/`;
  - existir classe agregadora de handlers, ou controller que use o contexto de dados;
  - houver referência entre features fora das "Referências aprovadas entre features" do Mapa do serviço
    (Princípio IV).
  O teste aceita apenas as exceções listadas em Desvios conhecidos, nomeadas pelo número do desvio (ex.: `D2`).
  Corrigir um desvio DEVE remover a exceção do teste junto com a linha da tabela.

**Racional**: com um caso de uso por arquivo, cada mudança toca um arquivo previsível, o agente que gera o código
encontra o padrão em qualquer feature, e as features evoluem, mudam de lugar ou são removidas sem quebrar umas às
outras.

### IV. Features isoladas umas das outras

- Um arquivo de uma feature NÃO DEVE referenciar nada de outra feature, nem das sub-features dela: `using`, nome
  qualificado, tipo, `nameof`, método de extensão, projeção, validação, command ou query. Isso vale também para
  rotas: uma feature não expõe casos de uso de outra.
- Dentro da mesma feature, as referências são permitidas: sub-feature → feature pai, feature pai → sub-feature e
  sub-feature → sub-feature irmã.
- A raiz de `Features/`, `Domain/` e `Infra/` NÃO DEVEM referenciar nenhuma feature. O que precisa de um tipo de
  feature pertence à feature.
- Cada feature é dona dos seus modelos de resposta, em `Response/`, com namespace terminado em `.Response`: o nome
  do schema OpenAPI sai desse segmento (`Response.<Feature>.<Variação>`), e outro nome muda o contrato.
- Uma necessidade entre features DEVE ser resolvida nesta ordem: duplicar o pouco necessário na própria feature;
  promover para a raiz de `Features/` o que for genérico; usar `Domain/` e `Infra/` diretamente, em vez do handler da
  outra feature; e só então pedir uma exceção.
- Uma referência nova entre features só entra com aprovação explícita de uma pessoa, registrada em "Referências
  aprovadas entre features" do Mapa do serviço. Um agente da fábrica que precise de uma referência dessas NÃO DEVE
  criá-la: ele para e relata (origem, destino, tipo, motivo, alternativas avaliadas e impacto).

**Racional**: uma feature que depende de outra deixa de poder evoluir sozinha; a dependência começa como um atalho e
termina como acoplamento que ninguém consegue desfazer.

### V. Contrato HTTP estável, versionado e documentado

- Toda rota DEVE ser versionada por segmento de URL (`v{version:apiVersion}/...`, com `[ApiVersion]`). Mudança
  incompatível num endpoint publicado (remover ou renomear rota, campo ou valor de enum, tornar obrigatório um campo
  opcional, mudar tipo ou código de status) DEVE sair numa versão nova da rota; a versão anterior continua até
  TODO(DESCONTINUAÇÃO_DA_API). Adição compatível pode entrar na versão atual.
- Recursos são identificados por `Guid` público na rota (`{painelId:Guid}`), nunca pelo id interno. Arquivar e
  restaurar, habilitar e desabilitar são ações explícitas da rota.
- As respostas DEVEM sair do `ResponseResult` do handler (`Ok`, `Created`, `NoContent`, `BadRequest`, `NotFound`,
  `Conflict`), com estes códigos: 200; 201 com `Location`; 204; 400 com os erros por campo; 401; 403; 404; 409; 500
  sem detalhe interno. Violação de chave única (SQL 2601/2627) responde 409; violação de chave estrangeira na
  remoção (547) responde 400 com a orientação de arquivar.
- Quando uma resposta tem variações (mínima, compacta, completa...), a variação DEVE ser escolhida pelo `Accept`, com
  media types declarados num só lugar em `src/Infra/`, e cada variação tem a sua projeção e o seu
  `ProducesResponseType`.
- A entrada DEVE ser validada na fronteira (DataAnnotations e `Validate()` do comando); requisição inválida responde
  400 e nunca chega ao domínio. Regras que dependem do banco ficam no handler, com `AddError`.
- O contrato publicado é o documento OpenAPI gerado pelo serviço: todo endpoint declara `[Tags]`, `[Description]`,
  os `ProducesResponseType` de cada status e media type e os exemplos de entrada; todo tipo de entrada tem schema
  nomeado `Request.<Feature>.<CasoDeUso>`. Endpoint sem documentação completa não entra.
- O código DEVE expressar a intenção só por nomes, tipos e estrutura. É PROIBIDO qualquer comentário em código C#
  (`//`, `/* */` e `///`), inclusive código comentado.
  - O contrato fica no documento OpenAPI, descrito pelos atributos dos endpoints.
  - O **porquê** das decisões fica na spec do job e, quando a decisão é transversal e duradoura, num ADR
    (`docs/adr/`).
  - A regra não óbvia fica num teste que a nomeia (Princípio X).
  - Não são comentários: diretivas de compilação (`#pragma`, `#if`) e `#region`.

**Racional**: clientes e gateway dependem do contrato HTTP; uma mudança incompatível sem versão nova quebra quem já
está em produção. O código é gerado e lido por agentes de IA: o contrato verificável é o OpenAPI, a spec e os testes,
não comentários.

### VI. Segurança e isolamento por locatário (NÃO NEGOCIÁVEL)

- Todo endpoint DEVE exigir autenticação por JWT e a política global de usuário autenticado com e-mail verificado
  (`email_verified`), exceto os marcados como públicos no Mapa do serviço.
- Todo endpoint de escrita DEVE declarar os papéis exigidos (`[Authorize(Roles = ...)]`) entre TODO(PAPÉIS); um
  endpoint sem declaração é desvio.
- Dados de locatário DEVEM implementar `ITenant` e ser isolados por filtro global de consulta do EF Core e por
  interceptor de sessão: uma consulta NUNCA devolve nem altera dado de outro locatário. O locatário vem do token,
  NUNCA do corpo, da rota ou da query string.
- Um recurso aninhado na rota DEVE ser conferido contra o pai da rota (o dispositivo pertence ao `painelId`
  informado); responder com um recurso de outro pai é falha de segurança.
- Desligar o isolamento numa consulta (`IgnoreQueryFilters`) só é permitido com justificativa em "Desvios
  justificados" do build e teste que prove que o resultado continua restrito.
- Segredos (connection strings, chaves de storage, segredos de integração, tokens) NUNCA são versionados, nem em
  `appsettings.json` nem em seed; em execução vêm de TODO(ORIGEM_DOS_SEGREDOS).
- `EnableSensitiveDataLogging` e o log de SQL com parâmetros só são permitidos em Development. Dados pessoais
  aparecem em log apenas mascarados ou por identificador.
- CORS DEVE listar as origens permitidas (TODO(ORIGENS_PERMITIDAS)); política que aceita qualquer origem é desvio.
- JSON com nome de tipo (`$type`) só pode ser lido com uma lista fechada de tipos permitidos, definida em
  `src/Infra/Json/`; aceitar tipo arbitrário é PROIBIDO.

**Racional**: um vazamento entre locatários ou um endpoint aberto por engano compromete todos os clientes de uma vez.

### VII. Dados e eventos compatíveis por padrão (NÃO NEGOCIÁVEL)

- O serviço tem um contexto de dados único em `Infra/Data/`, com o mapeamento por Fluent API em `Mappings/`.
- O esquema evolui só por migração EF Core em `Infra/Data/Migrations/`, aplicada por TODO(APLICAÇÃO_DAS_MIGRAÇÕES).
  Migração DEVE ser compatível com a versão anterior do serviço em execução (expandir, migrar os dados, depois
  contrair): remover ou renomear coluna exige duas entregas. Scripts destrutivos não ficam no repositório.
- Colunas JSON (value objects, parâmetros, metadados) DEVEM usar as opções de JSON únicas de `src/Infra/Json/`; o
  texto gravado é contrato com os dados já existentes e com os leitores fora do código: TODO(LEITORES_EXTERNOS).
- Eventos de integração ficam em `Domain/Events/`, são publicados pelo handler (`AddEvent`) e gravados no Outbox pelo
  `IUnitOfWork.Commit`, na mesma transação da mudança de estado. Mudar o formato de um evento publicado sem versão
  nova é PROIBIDO.
- O consumo de eventos DEVE ser idempotente, pelo Inbox com o id do evento.
- Dados iniciais (seed) DEVEM ser idempotentes e não podem conter segredos nem dados de um locatário real.
- Toda mudança em coluna JSON ou evento DEVE vir com teste de contrato que compare o texto gravado com o anterior.

**Racional**: banco e eventos sobrevivem a qualquer versão do código; um formato quebrado quebra outros serviços e
dados já gravados, e não se desfaz com um rollback.

### VIII. Dependências externas mínimas e isoladas

- Todo pacote externo DEVE estar ligado a uma necessidade do Mapa do serviço e justificar por que o .NET não basta.
  Pacote sem uso DEVE ser removido.
- Toda chamada a sistema externo (outro serviço, nuvem, provedor de terceiros) DEVE ficar atrás de uma interface em
  `Infra/`, com timeout, tratamento de falha e retentativa com backoff exponencial para erros transitórios.
- JSON: `System.Text.Json` com as opções de `src/Infra/Json/`. Newtonsoft.Json NÃO DEVE ser usado.

**Racional**: cada dependência é superfície de falha e de atualização; atrás de interface, ela pode ser trocada e
simulada nos testes.

### IX. Qualidade, resiliência e observabilidade

- .NET 10 com `Nullable` habilitado e `TreatWarningsAsErrors`: build com aviso é build quebrado. Supressões de aviso
  (`NoWarn`) são desvios.
- Formatação pelo CSharpier (`CSharpier.MsBuild`) e pelo `.editorconfig` da raiz, as fontes únicas de estilo.
- Endpoints e handlers DEVEM propagar o `CancellationToken` da requisição; código assíncrono NÃO DEVE bloquear.
- Datas DEVEM ser gravadas e trafegadas em UTC; fuso local apenas para exibição. Conversões de número e data NÃO
  DEVEM depender da cultura do servidor.
- Configuração DEVE vir de `appsettings` e variáveis de ambiente, validada no início; o serviço NÃO DEVE subir com
  configuração obrigatória ausente.
- O serviço DEVE expor `/health/live` e `/health/ready` e produzir logs estruturados, métricas e rastreamento por
  OpenTelemetry (exportação: TODO(TELEMETRIA)), com o identificador de correlação da requisição.
- Erros não tratados passam por um único tratador de exceções e respondem `ProblemDetails` sem detalhe interno.
- Listagens DEVEM ser filtradas por estado (ex.: `status` = recentes, ativos, arquivados) e paginadas, com tamanho de
  página padrão 20 e máximo 100; um endpoint NÃO DEVE devolver coleção sem limite.

### X. Todo comportamento é testado

- Toda mudança de comportamento DEVE vir com teste em `tests/<Serviço>.<Assunto>.Tests`:
  - regra de negócio: teste das entidades e dos handlers, sem HTTP;
  - endpoint: teste de integração do contrato HTTP (rota, status, corpo, media type, autorização e isolamento por
    locatário);
  - contrato: snapshot do JSON de todo tipo em `*.Response` (`Contrato/Snapshots/<Tipo>.json`), das colunas JSON e
    dos eventos do Outbox (Princípio VII). Aceitar uma mudança de contrato é gerar o snapshot de novo e revisar o
    diff no pull request.
- Correção de bug DEVE vir com o teste que o reproduz.
- Toda decisão não óbvia DEVE ter teste cujo nome declare a regra, para que uma mudança acidental falhe no build em
  vez de passar despercebida sem comentário que a explique.
- A ausência de comentários (Princípio V) é verificada por teste com o Roslyn (`Microsoft.CodeAnalysis.CSharp`), só no
  projeto de testes.
- Framework de testes: xUnit. Banco nos testes de integração: SQL Server em contêiner (Testcontainers). Execução
  obrigatória: todo build (`factory/checks.sh`). Os testes rodam em Debug.

### XI. Idioma dos nomes

- Nomes de conceitos do domínio de negócio DEVEM estar em português: entidades, value objects, enums, features,
  casos de uso (`AdicionarDispositivo`, `ObterPaineis`), eventos de domínio, rotas, campos da API, tabelas e
  colunas. Um nome é de domínio quando um especialista do negócio o usa e ele carrega regra de negócio.
- Nomes de código técnico DEVEM estar em inglês: infraestrutura, configuração, extensões, integrações e tipos
  auxiliares sem significado de negócio. Os arquivos de suporte da feature têm nome fixo (`Controller.cs`,
  `Projections.cs`, `Validations.cs`).
- Tipos e membros seguem PascalCase.
- Testes DEVEM ser expressos em português:
  - o método de teste tem como nome a regra verificada (ex.: `Sequencia_esgotada_nao_avanca`);
  - a classe de teste é `<TipoTestado>Tests` ou `<TipoTestado><Aspecto>Tests`, com o tipo no nome original.
- Mensagens de erro, de validação e de log são texto, não nomes, e DEVEM estar em português. As chaves de erro
  usam o nome do campo em camelCase.
- A tradução de cada termo DEVE seguir o glossário em `docs/glossario.md`. Um termo novo entra no glossário no pull
  request que o introduz.
- Nomes que fazem parte de contrato (rotas, campos da API, nomes de schema, colunas, eventos) mantêm o valor
  publicado mesmo quando o identificador no código muda.

**Racional**: o código é gerado por agentes de IA. Uma regra objetiva de idioma e uma tradução canônica por termo
evitam que agentes diferentes nomeiem o mesmo conceito de formas diferentes.

## Decisões de arquitetura (ADRs)

- Uma decisão transversal e duradoura (estrutura, dependência externa, formato de dados ou contrato, convenção que
  outras mudanças vão seguir) DEVE ser registrada num ADR em `docs/adr/`, no modelo `docs/adr/template.md`, com
  entrada no índice `docs/adr/README.md`. Decisões locais a uma mudança ficam só na spec do job.
- A fábrica cria o ADR com status `Proposto`; só uma pessoa o passa a `Aceito` ou `Rejeitado`.
- Um ADR aceito não é reescrito: uma decisão nova gera outro ADR, e o antigo passa a "Substituído por ADR-NNNN".
- O ADR não substitui esta constituição: a regra vigente continua aqui, e uma decisão que muda uma regra daqui exige
  emenda.

## Desvios conhecidos

Desvios existentes aceitos até serem corrigidos. A verificação de conformidade NÃO os reprova, mas reprova qualquer
mudança que os amplie. Numere D1, D2, … e não reaproveite números de desvios já corrigidos.

Nenhum.

## Entrega

- Artefato TODO(ARTEFATO_DE_ENTREGA), publicado em TODO(AMBIENTES) quando TODO(CONDIÇÃO_DE_PUBLICAÇÃO).
- As migrações são aplicadas antes de a nova versão receber tráfego.
- Toda entrega DEVE indicar quais features, dados ou eventos mudaram e se há mudança incompatível no contrato HTTP.

## Verificação de conformidade

Toda mudança DEVE declarar, na spec do job, as features, os dados e os eventos afetados e o impacto no contrato HTTP.
Os revisores conferem cada item abaixo; um item reprovado é `VERDICT: CHANGES`:

1. A mudança pertence ao contexto do serviço e não acessa dados de outro serviço; item novo entra no Mapa do
   serviço (I).
2. Regra de negócio no domínio e nos handlers; mecanismo técnico vindo de `Infra/`; sem repositório, AutoMapper,
   FluentValidation ou mediator de terceiros (II).
3. Um arquivo por caso de uso, com `Handler` aninhado, na pasta da feature; controller sem regra nem acesso a
   dados; leitura por query com projeção e `TagWith`; teste de arquitetura passando (III).
4. Nenhuma referência nova entre features sem aprovação registrada; modelos de resposta em `Response/` (IV).
5. Impacto no contrato HTTP classificado (compatível ou versão nova), com o documento OpenAPI completo (V).
6. Papéis declarados, recurso conferido contra o pai da rota e isolamento por locatário cobertos por teste; nenhum
   segredo ou dado pessoal exposto (VI).
7. Migração compatível com a versão anterior; colunas JSON e eventos inalterados ou versionados, com teste de
   contrato (VII).
8. Nenhum pacote ou integração externa nova sem justificativa e sem tratamento de falha (VIII).
9. Build sem avisos, cancelamento, UTC, configuração validada, telemetria e listagens paginadas nos endpoints
   alterados (IX).
10. Testes cobrindo o comportamento alterado, com os snapshots de contrato revisados (X).
11. Nenhum comentário em código, verificado pelo teste com o Roslyn (V, X).
12. Nomes novos ou alterados no idioma da sua natureza e na tradução do glossário; testes e mensagens em
    português (XI).

Violações justificadas DEVEM constar na seção "Desvios justificados" do `build.md` e da descrição do PR, e levam o
job a uma decisão humana.

## Governança

- Esta constituição prevalece sobre preferências individuais e sobre o estilo do código vizinho.
- Emendas são feitas por uma pessoa, por pull request que altere este arquivo. Versionamento: MAJOR para remover ou
  redefinir princípio; MINOR para princípio ou seção nova; PATCH para esclarecimentos. Corrigir um desvio remove a
  linha da tabela (PATCH).

**Versão**: 1.0.0 | **Ratificada em**: TODO(DATA_DE_RATIFICAÇÃO) | **Última emenda**: —
