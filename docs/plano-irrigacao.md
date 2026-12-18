# Plano da API Irrigação

Decomposição do `docs/prd/PRD-IRR-0001_Proposta-Formalizacao-D193.md` em issues para a API .NET `Irrigacao.Api`,
seguindo `docs/constituicao.md`. A API cobre as regras com efeito em dados ou em operações; o comportamento de tela
(navegação, confirmações, preservação de critérios entre telas, formatação) fica no aplicativo, que consome a API.

## Issues e ordem de execução

| Ordem | Issue | Título | Depende de |
|---|---|---|---|
| 1 | #7 | Criar a solução .NET do serviço Irrigação com build e testes de arquitetura | — |
| 2 | #8 | Implementar os mecanismos técnicos: mediator, resultados HTTP, validação, versionamento e OpenAPI | #7 |
| 3 | #9 | Proteger a API com JWT, isolamento por conta e permissões por funcionalidade | #8 |
| 3 | #10 | Configurar persistência no SQL Server, migrações e Outbox de eventos | #8 |
| 3 | #11 | Integrar com Automação, Setores e Filtros para situação, vínculos e medidas | #8 |
| 4 | #12 | Modelar o agregado Irrigação com identificação única por conta | #9, #10 |
| 5 | #13 | Adicionar irrigação (FUN_IRR_ADICIONAR_IRRIGACAO) | #12 |
| 5 | #14 | Gerenciar irrigações: existência, agrupamentos, ordenação e pesquisa (FUN_IRR_GERENCIAR_IRRIGACOES) | #12 |
| 5 | #16 | Consultar detalhes da irrigação (FUN_IRR_DETALHES_IRRIGACAO) | #12, #11 |
| 6 | #15 | Exibir métodos, setores ativos, vazão e pressão nas irrigações e pesquisar por métodos | #14, #11 |
| 6 | #17 | Alterar identificação da irrigação (FUN_IRR_ALTERAR_IDENTIFICACAO) | #16 |
| 6 | #18 | Arquivar irrigação (FUN_IRR_ARQUIVAR_IRRIGACAO) | #16 |
| 6 | #19 | Restaurar irrigação (FUN_IRR_RESTAURAR_IRRIGACAO) | #16 |
| 6 | #20 | Remover irrigação com verificação conjunta de impedimentos (FUN_IRR_REMOVER_IRRIGACAO) | #16 |

Issues com a mesma ordem podem correr em paralelo.

## Rastreabilidade das funcionalidades

| FUN | Issue | Endpoint |
|---|---|---|
| FUN_IRR_IRRIGACAO | #14 | `GET v1/irrigacoes/existencia` (entrada: onboarding ou gerenciamento) |
| FUN_IRR_GERENCIAR_IRRIGACOES | #14, #15 | `GET v1/irrigacoes` (variações listagem e card) |
| FUN_IRR_ADICIONAR_IRRIGACAO | #13 | `POST v1/irrigacoes` |
| FUN_IRR_DETALHES_IRRIGACAO | #16 | `GET v1/irrigacoes/{irrigacaoId}` |
| FUN_IRR_ALTERAR_IDENTIFICACAO | #17 | `PUT v1/irrigacoes/{irrigacaoId}/identificacao` |
| FUN_IRR_ARQUIVAR_IRRIGACAO | #18 | `POST v1/irrigacoes/{irrigacaoId}/arquivar` |
| FUN_IRR_RESTAURAR_IRRIGACAO | #19 | `POST v1/irrigacoes/{irrigacaoId}/restaurar` |
| FUN_IRR_REMOVER_IRRIGACAO | #20 | `GET v1/irrigacoes/{irrigacaoId}/remocao`, `DELETE v1/irrigacoes/{irrigacaoId}` |

Eventos da seção 9.1 (`EVT_IRR_SOLICITACAO_CRIACAO_SETORES`, `EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_RETENCAO`,
`EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_SEGURANCA`): #13, com o Outbox de #10. Eventos recebidos: não se aplica.

## Rastreabilidade das regras de negócio

"Aplicativo" indica regra de apresentação ou navegação, sem endpoint próprio; a issue entre parênteses fornece o
dado que o aplicativo usa. "Externo" indica regra que cabe a outro contexto.

| RN | Onde |
|---|---|
| RN01 | #9 (todas as issues de funcionalidade testam o isolamento) |
| RN02, RN05 | #14 |
| RN03, RN04 | Aplicativo (#14) |
| RN06–RN09 | #12, #13, #17 |
| RN10 | #16, #17 |
| RN11, RN12 | Aplicativo |
| RN13 | #13 |
| RN14 | #13, #16 (nenhum endpoint altera as quantidades iniciais) |
| RN15–RN18 | Aplicativo |
| RN19 | #12, #13 |
| RN20–RN23 | #13, #10 |
| RN24 | #12 |
| RN25 | #16 (o estado não é apresentado como prontidão operacional) |
| RN26 | #11, #16 |
| RN27, RN28 | Externo: Automação |
| RN29, RN30 | #16, #18 |
| RN31 | Aplicativo (#16, #18) |
| RN32 | #16, #19 |
| RN33 | #18, #19 |
| RN34, RN35 | Externo: Setores, Filtros e Automação consultam o estado (#16) |
| RN36 | #16, #20 |
| RN37–RN39 | #20 |
| RN40 | Aplicativo (#20) |
| RN41, RN42 | #20; remoção dos vinculados é externa |
| RN43–RN47 | #14 |
| RN48 | Aplicativo |
| RN49 | #14 (ordenação ignorada em Recentes), aplicativo |
| RN50, RN51 | Aplicativo |
| RN52 | #12, #13, #17, #18, #19 |
| RN53, RN55 | #14, #15 |
| RN54 | #14 (identificação), #15 (métodos) |
| RN56, RN57 | Aplicativo |
| RN58, RN59 | #14 |
| RN60–RN66, RN68 | #15 |
| RN67, RN69 | #15 (valores sem arredondamento), aplicativo (formatação e traço) |
| RN70–RN71 | Aplicativo (#16) |
| RN72–RN75 | Aplicativo |
| RN76 | #17, #18, #19 (respondem com os detalhes atualizados) |
| RN77 | Aplicativo (#14) |
| RN78 | Aplicativo |
| RN79 | Todas (nenhum endpoint coletivo) |
| RN80 | #13 |
| RN81, RN82 | #15 |
| RN83 | #14 |
| RN84 | #11, #20 |
| RN85 | #9 |
| RN86 | Auditoria geral da plataforma (fora deste serviço); CP11 em #12 |
| RN87 | #20 |
| RN88 | #13 |
| RN89 | #11, #16, #18, #20 |
| RN90 | Aplicativo (#20) |

## Pendências do PRD que afetam a API

- Contexto Contas e Controle de Autorizações sem FUN registrada: nomes dos claims de conta e de permissões (#9).
- Contextos Automação, Setores, Filtros de retenção e Filtros de segurança sem FUN nem contrato: contratos
  provisórios atrás de interfaces (#11).
- Pesquisa por métodos sobre todas as irrigações da conta depende de uma consulta por conta no contexto Setores (#15).
- Broker de mensageria dos eventos emitidos (#10).
- Contagem dos 40 caracteres da identificação com emojis (#12) e alteração para a mesma grafia (#17).
