# Mapa do serviço

O mapa define o que o serviço expõe, de quais dados é dono e com quem conversa (`docs/constituicao.md`, Princípio I).
Remover ou mudar de forma incompatível um item publicado é mudança incompatível (Princípios V e VII). Toda feature,
tabela, evento ou integração nova entra aqui no mesmo pull request.

## Features

<!-- Uma linha por feature ou sub-feature (pasta em src/Features/). "Acesso" = papéis exigidos na escrita;
     "público" só com justificativa. -->
| Feature | Rota base | Versão | Acesso | Agregado principal |
|---|---|---|---|---|
| `Irrigacoes` | `v1/irrigacoes` (`GET` listagem por agrupamento, ordenação e termo; `GET existencia`; `POST` inclusão; `GET {irrigacaoId}` detalhes; `PUT {irrigacaoId}/identificacao` alteração da identificação) | 1 | FUN (`FUN_IRR_GERENCIAR_IRRIGACOES` na listagem e na existência, `FUN_IRR_ADICIONAR_IRRIGACAO` no `POST`, `FUN_IRR_DETALHES_IRRIGACAO` nos detalhes, `FUN_IRR_ALTERAR_IDENTIFICACAO` na alteração da identificação) | `Irrigacao` |

## Endpoints técnicos públicos

<!-- Rotas sem feature e sem versão que não exigem JWT (Princípio VI). -->
| Rota | Método | Acesso | Motivo |
|---|---|---|---|
| `/health/live` | `GET` | público | O orquestrador consulta a rota sem token para saber se o processo está vivo. |
| `/health/ready` | `GET` | público | O orquestrador consulta a rota sem token para saber se o serviço pode receber tráfego. |
| `/openapi/v1.json` | `GET` | público | Clientes e gateway leem sem token o contrato publicado da versão 1 (Princípio V). |

## Referências aprovadas entre features

<!-- Princípio IV. Só uma pessoa adiciona linhas aqui; uma referência que não esteja aqui é violação. -->
| Data | Origem → Destino | Aprovado por | Motivo |
|---|---|---|---|
| Transporte de eventos de integração (broker pendente) | Publicar os eventos do Outbox para os outros contextos (ADR-0004) | Nenhum: implementação de log (`LogOutboxTransport`) até a escolha do broker | Falha do envio mantém o evento pendente e é retentada com backoff exponencial (5 s, dobrando até 5 min) |

## Dados próprios

<!-- Schemas e tabelas de que o serviço é dono. -->
| Tabela | Conteúdo | Escrita por |
|---|---|---|
| `dbo.Irrigacoes` | As irrigações de cada conta (`ContaId`), com identificação única na conta, arquivadas incluídas (índice `IX_Irrigacoes_ContaId_ChaveComparacao`, RN06). | Só este serviço. |
| `dbo.OutboxMessages` | Eventos de integração pendentes e publicados, do próprio serviço (ADR-0004). | Só `IUnitOfWork.Commit` grava novas linhas; o publicador do Outbox marca tentativas e publicação. |

## Eventos

| Evento | Direção | Publicado por / consumido por | Leitor do outro lado |
|---|---|---|---|
| `EVT_IRR_SOLICITACAO_CRIACAO_SETORES` | Publicado | `Irrigacoes` / `AdicionarIrrigacao`, quando a quantidade de setores é maior que zero | Setores |
| `EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_RETENCAO` | Publicado | `Irrigacoes` / `AdicionarIrrigacao`, quando a quantidade de filtros de retenção é maior que zero | Filtros de retenção |
| `EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_SEGURANCA` | Publicado | `Irrigacoes` / `AdicionarIrrigacao`, quando a quantidade de filtros de segurança é maior que zero | Filtros de segurança |

## Integrações externas

| Sistema | Para quê | Pacote | Falha tratada como |
|---|---|---|---|
| Automação (`IAutomacaoGateway`) | Situação da integração com a automação de cada irrigação (CP03, RN26, RN89). Contrato provisório, sem autenticação de saída (ADR-0002). | `Microsoft.Extensions.Http.Resilience` | "indisponível": nunca um quinto estado nem um estado presumido. |
| Setores (`ISetoresGateway`) | Vínculos com setores (RN37) e consolidado dos setores, individual ou em lote: métodos de irrigação, setores ativos, vazão e pressão de trabalho (CP04, CP08–CP10, RN60, RN62, RN64–66, RN81). Contrato provisório, sem autenticação de saída (ADR-0002). | `Microsoft.Extensions.Http.Resilience` | Vínculos: "não foi possível verificar", que impede a remoção (RN84, RN89). Consolidado: "indisponível" por irrigação, nunca zero ou vazio. |
| Filtros de retenção (`IFiltrosRetencaoGateway`) | Vínculos com filtros de retenção (RN37). Contrato provisório, sem autenticação de saída (ADR-0002). | `Microsoft.Extensions.Http.Resilience` | "não foi possível verificar", que impede a remoção (RN84, RN89). |
| Filtros de segurança (`IFiltrosSegurancaGateway`) | Vínculos com filtros de segurança (RN37). Contrato provisório, sem autenticação de saída (ADR-0002). | `Microsoft.Extensions.Http.Resilience` | "não foi possível verificar", que impede a remoção (RN84, RN89). |
| Provedor de identidade (emissor do JWT) | Emite o token de acesso validado em toda requisição: usuário autenticado, `email_verified`, conta atual e permissões por funcionalidade (Princípio VI). Emissor, audiência e chaves vêm de `Authentication:Schemes:Bearer`; os nomes das claims de conta e permissões são provisórios (`Security:ClaimTypes`). | `Microsoft.AspNetCore.Authentication.JwtBearer` (com `Microsoft.Bcl.Cryptography` fixado na versão corrigida da dependência transitiva) | Token ausente, inválido ou com chave desconhecida: 401. Sem `email_verified` verdadeiro ou sem a permissão da funcionalidade: 403. Sem configuração, todo token é rejeitado. |
