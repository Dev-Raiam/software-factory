# ADR-0004: Gravar eventos de integração num Outbox transacional e publicá-los em segundo plano

- **Status**: Aceito
- **Data**: 18/12/2026
- **Decisores**: mantenedores do serviço
- **Relacionado**: Princípios II, V, VI, VII e VIII da constituição; job `factory/004-configurar-persist-ncia-no`
  (issue #10); ADR-0001

## Contexto e problema

A inclusão de uma irrigação precisa pedir a outros contextos a inicialização de setores e filtros (PRD, seção 9.1)
sem perder a atomicidade da inclusão (RN22). O Princípio VII exige que os eventos de integração sejam gravados num
Outbox pelo `IUnitOfWork.Commit`, na mesma transação da mudança de estado, e o Princípio VI exige isolamento por
locatário no contexto de dados. O broker ainda não foi escolhido. Sem uma convenção registrada, o formato do registro
de evento, a semântica de entrega e o tratamento de erros do banco seriam decididos de novo a cada feature (#13 e
seguintes).

## Fatores de decisão

- Mudança de estado e eventos gravados juntos ou nenhum dos dois.
- Formato do evento estável, independente do nome da classe C#.
- Nenhum tipo CLR criado a partir de texto lido do banco.
- Falha do transporte não perde o evento nem derruba o serviço.
- Nenhum dado de outra conta lido ou alterado, mesmo por engano.
- O mínimo de pacotes externos.

## Opções consideradas

1. Tabela Outbox no contexto de dados do serviço, gravada pelo `Commit` no mesmo `SaveChanges`, e um publicador em
   segundo plano que envia por uma interface de transporte.
2. Publicar no broker dentro do handler, depois do `SaveChanges`: rejeitado. Uma falha entre os dois passos perde o
   evento ou publica um evento de uma mudança desfeita.
3. Transação distribuída entre banco e broker: rejeitado. Não há broker escolhido, e o custo operacional é alto.

## Decisão

- **Contexto de dados**: `IrrigacaoDbContext` (`src/Infra/Data/`) é o único `DbContext`. Mapeia só por Fluent API, com
  as configurações de `Infra/Data/Mappings/`. A connection string vem de `ConnectionStrings:Irrigacao`
  (`ConnectionStrings__Irrigacao`), é validada na inicialização e nunca é versionada. `EnableSensitiveDataLogging` só
  em Development.
- **Unidade de trabalho**: `IUnitOfWork<TContexto>` expõe o contexto (sem repositórios) e
  `Commit(eventos, cancellationToken)`, que adiciona uma linha de Outbox por evento e grava tudo num único
  `SaveChangesAsync`, numa transação. Se algo falha, nada fica gravado e a exceção sobe. O handler usa
  `AddEvent(evento)` e o auxiliar `Commit(unitOfWork, cancellationToken)` de `CommandHandler`, que só limpa os eventos
  pendentes depois de um commit bem-sucedido.
- **Evento**: `IntegrationEvent` (`src/Infra/Events/`) tem `Id` (`Guid` novo por instância), `OccurredAt` (UTC) e o nome
  de contrato declarado pelo evento concreto (por exemplo, `EVT_IRR_SOLICITACAO_CRIACAO_SETORES`). Eventos concretos
  ficam em `src/Domain/Events/`.
- **Tabela `dbo.OutboxMessages`** (migração `Inicial`): `Id` (o id do evento, chave primária), `Type` (o nome de
  contrato, até 200 caracteres), `Payload` (o JSON do evento), `OccurredAt` (UTC), `Attempts`, `NextAttemptAt` (UTC,
  nulo), `PublishedAt` (UTC, nulo) e `LastError` (até 2000 caracteres, nulo), com índice em
  (`PublishedAt`, `NextAttemptAt`, `OccurredAt`).
- **`Type` versus `Payload`**: `Type` guarda o nome de contrato, não o nome da classe; renomear a classe não muda o
  contrato. O nome de contrato não entra no payload. O payload é serializado com `ServiceJsonOptions.Default` pelo tipo
  em tempo de execução do evento. Mudar o formato de um evento publicado exige versão nova, e o snapshot de contrato
  (`Contrato/Snapshots/`) acusa a mudança.
- **Publicador**: `OutboxPublisher` lê, sem rastreamento e com `TagWith`, até 50 linhas confirmadas e não publicadas
  cujo `NextAttemptAt` é nulo ou venceu, em ordem de `OccurredAt`. Para cada uma chama o transporte
  (`IOutboxTransport`), que recebe o id, o nome de contrato e o payload como texto, e marca `PublishedAt`. Nunca cria
  um tipo CLR a partir de `Type`.
- **Falha e backoff**: numa falha do transporte (qualquer exceção que não seja cancelamento), a linha continua
  pendente, `Attempts` sobe, `LastError` guarda a mensagem truncada e `NextAttemptAt` passa a agora + 5 s × 2^(tentativas
  − 1), limitado a 5 min. O lote segue para a próxima linha.
- **Serviço em segundo plano**: `OutboxPublisherService` roda um lote a cada 5 s, com um escopo de DI novo por ciclo,
  para no cancelamento do host e registra em log (em português) a falha de um ciclo, inclusive tabela ausente, sem
  derrubar o host. Atrasos, limite, lote e intervalo são constantes no código, não configuração.
- **Entrega pelo menos uma vez**: se o envio funciona e a marcação falha, o evento é enviado de novo; os consumidores
  usam o Inbox com o id do evento (Princípio VII).
- **Uma instância**: o desenho supõe uma única instância do serviço publicando. Várias instâncias exigem bloqueio ou
  lease, fora deste ADR.
- **Transporte**: até a escolha do broker, `LogOutboxTransport` registra só o id e o nome de contrato, nunca o payload
  (Princípio VI).
- **Isolamento por locatário**: entidades de conta implementam `ITenant` (`ContaId`). O contexto aplica a toda entidade
  `ITenant` do modelo, inclusive de contextos derivados, um filtro global pela conta atual (`ICurrentTenant`); sem conta,
  nenhuma linha volta. `TenantSaveChangesInterceptor` carimba a conta atual nas inclusões e lança
  `InvalidOperationException` quando não há conta ou quando a inclusão, alteração ou remoção toca outra conta.
  `ContaId` é token de concorrência em toda entidade `ITenant`: todo UPDATE e DELETE filtra também por `ContaId`, e
  uma entidade de outra conta anexada com o `ContaId` de quem chama não é alterada nem removida
  (`DbUpdateConcurrencyException`). A conta
  vem do token, pela implementação de `ICurrentTenant` da issue #9; até lá, `NoCurrentTenant` não devolve conta.
  Nenhum código de `src/` usa `IgnoreQueryFilters`.
- **Erros do SQL Server**: `SqlServerExceptionHandler`, antes do tratador global, responde 409 para 2601/2627
  (`ResponseResult.Conflict`) e 400 com a chave `id` e a orientação de arquivar para 547 quando todas as entradas com
  falha eram remoções. O resto segue para o tratador global (500). A resposta nunca traz mensagem, restrição, tabela ou
  nome de exceção do SQL. Os valores da chave duplicada não chegam aos logs: 2601/2627 são registrados como aviso só
  com o código do erro e o nome do índice ou da restrição, e o contexto não registra os eventos de falha do EF Core
  (`SaveChangesFailed`, `CommandError`), cujo texto traria esses valores; a exceção de uma falha não mapeada continua
  registrada pelo tratador global.
- **Pacotes** (Princípio VIII): `Microsoft.EntityFrameworkCore.SqlServer` (o .NET não tem acesso a dados relacional
  com migrações; o Princípio VII exige EF Core) e `Microsoft.EntityFrameworkCore.Design` (`PrivateAssets=all`, só para
  gerar migrações), ambos 10.0.16, e a ferramenta local `dotnet-ef` 10.0.16 em `.config/dotnet-tools.json`.

## Consequências

### Positivas

- A mudança de estado e os eventos nunca divergem.
- O formato do evento é contrato explícito, coberto por snapshot.
- Uma consulta esquecida não vaza dado de outra conta.

### Negativas

- Entrega pelo menos uma vez: consumidores precisam ser idempotentes.
- Latência de publicação de até um intervalo de polling.
- Uma só instância publicando, até haver coordenação entre instâncias.
- O publicador consulta o banco a cada 5 s mesmo sem eventos.

## Verificação

- `tests/Irrigacao.Integracao.Tests`: `UnitOfWorkTests` (atomicidade), `OutboxPublisherTests` (entrega única, transação
  desfeita, backoff, transporte de log), `OutboxMessageContratoTests` (snapshot), `IrrigacaoDbContextTenantTests`,
  `SqlServerExceptionHandlerTests`, `DataServiceCollectionExtensionsTests` e `IrrigacaoDbContextMigrationsTests`.
- `tests/Irrigacao.Infra.Tests/CommandHandlerTests`: os eventos pendentes só saem da lista depois do commit.
- `tests/Irrigacao.Arquitetura.Tests`: nenhum controller depende do contexto de dados ou de `IUnitOfWork<>`.

## Referências

- `docs/constituicao.md`, Princípios II, V, VI, VII e VIII.
- PRD-IRR-0001, RN22 e seção 9.1.
- Spec do job `factory/004-configurar-persist-ncia-no` (issue #10).
- `src/Infra/Data/`, `src/Infra/Events/`, `src/Infra/Outbox/`, `src/Infra/Tenancy/`,
  `src/Infra/Errors/SqlServerExceptionHandler.cs`.
