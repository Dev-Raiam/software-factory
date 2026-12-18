# ADR-0002: Integrar com outros contextos por HTTP com resiliência padronizada

- **Status**: Proposto
- **Data**: 18/12/2026
- **Decisores**: mantenedores do serviço
- **Relacionado**: Princípios I, II, VIII e IX da constituição; job `factory/005-integrar-com-automa-o` (issue #11); ADR-0001

## Contexto e problema

A Irrigação depende de informações que pertencem a outros contextos: a situação da integração com a automação
(CP03, RN26), os vínculos com setores, filtros de retenção e filtros de segurança (RN37) e o consolidado dos setores
(CP04, CP08–CP10, RN60, RN62, RN64–66, RN81). O Princípio I proíbe ler o banco desses contextos, e o Princípio VIII
exige que toda chamada externa fique atrás de uma interface em `Infra/`, com timeout, tratamento de falha e
retentativa com backoff exponencial.

Uma falha nessas consultas não pode virar um estado presumido: a situação da automação fica "indisponível" (RN89) e
uma verificação de vínculos que falha impede a remoção (RN84, RN89). Sem um padrão único, cada integração nova
escolheria o seu jeito de medir tempo, retentar e devolver a falha, e as regras de negócio que dependem disso
divergiriam. Os contextos ainda não publicaram contratos (PRD, seções 5 e 7.3).

## Fatores de decisão

- Nenhuma leitura do banco de outro contexto (Princípio I).
- Um único mecanismo de resiliência, em `src/Infra/`, reutilizado por todas as integrações (Princípio II).
- Tempo total limitado, retentativa só de erros transitórios, com backoff exponencial (Princípio VIII).
- A falha é um resultado explícito, nunca uma exceção não tratada nem um valor padrão do domínio (RN84, RN89).
- O cancelamento pedido pelo chamador é respeitado (Princípio IX).
- Configuração validada na inicialização (Princípio IX).
- O mínimo de dependências externas, cada uma justificada (Princípio VIII).

## Opções consideradas

1. HTTP com `IHttpClientFactory` e o pipeline de resiliência do pacote `Microsoft.Extensions.Http.Resilience`
   (Polly v8), definido uma vez em `src/Infra/Integrations/`.
2. Laço de retentativa escrito à mão sobre `HttpClient`: rejeitado. A biblioteca base do .NET não tem retentativa nem
   backoff, e reimplementar timeout por tentativa, timeout total, jitter, `Retry-After` e a classificação de erros
   transitórios é código de infraestrutura que diverge e envelhece.
3. Ler as tabelas dos outros contextos: rejeitado, proibido pelo Princípio I.
4. Manter uma cópia local alimentada por eventos: rejeitado por ora. Os contextos ainda não publicam esses eventos, e
   os vínculos precisam de resposta atual no momento da remoção.

## Decisão

Toda integração com outro contexto segue este padrão:

- Uma interface por contexto em `src/Infra/Integrations/<Contexto>/`, com uma implementação HTTP registrada como
  typed client do `IHttpClientFactory`, pelo único registro `AddIntegrations()` chamado em `src/Setup/ApiConfig.cs`.
- Opções por contexto em `Integrations:<Contexto>`: `BaseUrl` obrigatória, URI absoluta `http` ou `https`;
  `TotalTimeout` (padrão 5 s), `AttemptTimeout` (padrão 2 s), `MaxRetryAttempts` (padrão 2, de 0 a 5) e
  `RetryBaseDelay` (padrão 200 ms). Validadas com DataAnnotations e `Validate(...)`, com `ValidateOnStart()`: o
  serviço não sobe com uma URL ausente ou inválida. As URLs provisórias ficam só em `appsettings.Development.json`.
- Um pipeline de resiliência único, de fora para dentro: timeout total, que cobre todas as tentativas e esperas;
  retentativa com `DelayBackoffType.Exponential`, só para `HttpRequestException`, timeout de tentativa, 408, 429 e
  5xx; timeout por tentativa. Os demais 4xx não são retentados.
- Toda falha de rede, de tempo, de status ou de desserialização vira um resultado explícito: "indisponível" ou
  "não foi possível verificar". O cancelamento do chamador propaga `OperationCanceledException`. Cada resultado
  indisponível escreve um `Warning`, em português, sem o corpo da resposta.
- A conta é parâmetro de cada método. A integração nunca a lê da requisição de entrada.
- JSON com `System.Text.Json`, em camelCase, com opções locais a esses contratos até que as opções únicas de
  `src/Infra/Json/` (ADR-0001, issue #8) sejam mescladas.
- Os contratos de saída são provisórios e não levam autenticação. Ambos mudam quando os contextos publicarem os
  seus contratos.

## Consequências

### Positivas

- Um padrão previsível para cada integração nova: interface, opções, registro e resultado explícito.
- O consumidor (os casos de uso das issues #15, #16, #18 e #20) trata a indisponibilidade como valor, sem
  `try/catch`, e os testes usam fakes das interfaces.
- O tempo máximo de uma consulta é limitado pela configuração, com retentativas incluídas.

### Negativas

- Uma dependência externa nova, `Microsoft.Extensions.Http.Resilience`, e a sua dependência transitiva Polly.
- Os contratos de saída são provisórios e as chamadas vão sem autenticação: uma lacuna a fechar quando os contextos
  publicarem os seus contratos.
- As opções de JSON locais duplicam temporariamente as de `src/Infra/Json/` até a migração pós-#8.
- Sem circuit breaker nem cache: um contexto fora do ar custa o tempo total configurado a cada consulta.

## Verificação

- Os testes em `tests/Irrigacao.Integracao.Tests/Integrations/` constroem as integrações pelo mesmo
  `AddIntegrations()` da API, trocando só o handler primário, e provam o timeout total, a retentativa de 503, a
  ausência de retentativa de 404, o cancelamento, os resultados explícitos e a falha de inicialização sem
  `BaseUrl`.
- Item 8 da verificação de conformidade: nenhuma integração nova sem interface, sem este pipeline ou sem resultado
  explícito de falha.

## Referências

- `docs/constituicao.md`, Princípios I, II, VIII e IX.
- `docs/prd/PRD-IRR-0001_Proposta-Formalizacao-D193.md`, seções 5 e 7.3; CP03, CP04, CP08–CP10; RN26, RN37, RN60,
  RN62, RN64–66, RN69, RN81, RN84 e RN89.
- `docs/mapa-do-servico.md`, "Integrações externas".
- `src/Infra/Integrations/IntegrationsRegistration.cs` e `src/Infra/Integrations/IntegrationOptions.cs`.
