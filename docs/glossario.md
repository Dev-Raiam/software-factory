# Glossário

Tradução canônica de cada termo entre o domínio (português) e o código técnico (inglês)
(`docs/constituicao.md`, Princípio XI). Um termo novo entra aqui no pull request que o introduz.

| Termo do domínio (pt-BR) | Nome no código técnico (en) | Definição |
|---|---|---|
| Irrigação | `Irrigacao` | Sistema de irrigação cadastrado na conta; agregado raiz do serviço (PRD-IRR-0001). |
| Conta | `Conta` | Conta selecionada que isola dados e operações (RN01); vem do token. |
| Identificação | `Identificacao` | Nome da irrigação, único na conta (CP01, RN06–09). |
| Chave de comparação | `ChaveComparacao` | Identificação sem diferença de caixa, acentos e espaços externos, única na conta (RN06, RN07). |
| Estado cadastral | `EstadoCadastral` | Ativa ou Arquivada (CP02, RN24). |
| Ativa | `Ativa` | Estado cadastral inicial e de uso operacional. |
| Arquivada | `Arquivada` | Estado cadastral que restringe o uso operacional dos vinculados (RN34). |
| Situação da integração com a automação | `SituacaoAutomacao` | Obtida do contexto Automação (CP03, RN26). |
| Não credenciada | `NaoCredenciada` | Processo de credenciamento não iniciado. |
| Aguardando credenciamento | `AguardandoCredenciamento` | Processo iniciado e não concluído. |
| Credenciada | `Credenciada` | Credenciamento concluído e vigente. |
| Descredenciada | `Descredenciada` | Credenciamento anterior encerrado. |
| Métodos de irrigação | `MetodosIrrigacao` | Métodos consolidados dos setores vinculados (CP04, RN60). |
| Setor | `Setor` | Registro do contexto Setores vinculado à irrigação. |
| Filtro de retenção | `FiltroRetencao` | Registro do contexto Filtros de retenção (CP05). |
| Filtro de segurança | `FiltroSeguranca` | Registro do contexto Filtros de segurança (CP06). |
| Quantidade de inicialização | `QuantidadeInicializacao` | Quantidade inicial de setores ou filtros informada na inclusão (CP05–07). |
| Setores ativos | `SetoresAtivos` | Quantidade de setores ativos vinculados (CP08, RN62). |
| Vazão de trabalho | `VazaoTrabalho` | Maior vazão válida dos setores, em m³/h (CP09, RN64). |
| Pressão de trabalho | `PressaoTrabalho` | Maior pressão válida dos setores, em kgf/cm² (CP10, RN65). |
| Última movimentação cadastral | `UltimaMovimentacao` | Data e hora, em UTC, da última inclusão, alteração de identificação, arquivamento ou restauração (CP11, RN52). |
| Agrupamento | `Agrupamento` | Recentes, Ativas, Arquivadas ou Todas (CP12). |
| Ordenação | `Ordenacao` | Identificação A-Z ou Z-A, movimentação mais recente ou mais antiga (CP13). |
| Página | `Pagina` | Número da página pedida numa listagem, a partir de 1; padrão 1 (Princípio IX). |
| Tamanho da página | `TamanhoPagina` | Quantidade de itens pedida por página numa listagem; padrão 20, máximo 100 (Princípio IX). |
| Termo de pesquisa | `TermoPesquisa` | Texto pesquisado na identificação e nos métodos (CP14). |
| Existência | `Existencia` | Resposta que diz se a conta tem alguma irrigação, ativa ou arquivada (FUN_IRR_GERENCIAR_IRRIGACOES). |
| Listagem | `Listagem` | Item da lista paginada de irrigações da conta: id público, identificação, estado cadastral e última movimentação (FUN_IRR_GERENCIAR_IRRIGACOES). |
| Impedimento | `Impedimento` | Condição que impede arquivar ou remover (RN30, RN37–39, RN84, RN89). |
| Evento de integração | `IntegrationEvent` | Fato publicado para outros contextos pelo Outbox, com id, momento em UTC e nome de contrato (Princípio VII, ADR-0004). |
| Usuário | `User` | Pessoa autenticada pelo token JWT; dele vêm a conta atual e as permissões (Princípio VI). |
| Funcionalidade (FUN) | `Funcionalidade` | Funcionalidade do aplicativo identificada por um código `FUN_IRR_*` (PRD-IRR-0001, seção 5); cada uma tem a política de autorização de mesmo nome. |
| Permissão | `Permissoes` | Código de funcionalidade concedido ao usuário e levado no token; o endpoint exige a permissão da sua funcionalidade. |
| Locatário | `Tenant` | A conta dona dos dados, identificada por `ContaId`; vem do token (Princípio VI). |
| Solicitação de criação | `SolicitacaoCriacao` | Evento que pede a outro contexto a inicialização de setores ou filtros (seção 9.1). |
| Vínculos | `Vinculos` | Registros de outro contexto (setores, filtros de retenção, filtros de segurança) ligados à irrigação (RN37). |
| Verificação de vínculos | `VerificacaoVinculos` | Resultado da consulta de vínculos a outro contexto: com vínculos, sem vínculos ou não foi possível verificar (RN37, RN84, RN89). |
| Com vínculos | `ComVinculos` | O contexto consultado confirmou que há vínculos com a irrigação. |
| Sem vínculos | `SemVinculos` | O contexto consultado confirmou que não há vínculos com a irrigação. |
| Não foi possível verificar | `NaoVerificado` | O contexto consultado não respondeu de forma válida; impede a remoção (RN84, RN89). |
| Indisponível | `Indisponivel` | Sem resposta válida do contexto dono da informação; nunca é um estado do domínio (RN26, RN89). |
| Consolidado dos setores | `ConsolidadoSetores` | Métodos de irrigação, setores ativos, vazão e pressão de trabalho de uma irrigação, calculados pelo contexto Setores (CP04, CP08–CP10, RN81). |
| Detalhes | `Detalhes` | Identificação, estado cadastral, situação da automação e ações de uma irrigação (FUN_IRR_DETALHES_IRRIGACAO). |
| Ação | `Acao` | Operação oferecida nos detalhes da irrigação, com disponibilidade e habilitação (RN10, RN29–30, RN32, RN36). |
| Disponível | `Disponivel` | A ação é oferecida no estado cadastral atual da irrigação. |
| Habilitada | `Habilitada` | A ação disponível pode ser executada agora; uma ação indisponível nunca é habilitada. |
