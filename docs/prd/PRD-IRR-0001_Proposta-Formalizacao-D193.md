# PRD-IRR-0001 — Irrigação

**Identificador candidato:** PRD-IRR-0001  
**Versão:** não atribuída  
**Situação:** proposta de formalização D193 — registro oficial pendente  
**FUN principal proposta:** FUN_IRR_IRRIGACAO  
**Superior:** não se aplica (raiz).

> Conteúdo de negócio validado em D178; proposta de regularização documental D193 conforme NOR-APP-0015 v1.1. Referências futuras não constituem registros oficiais.

## 1. Conteúdo de negócio

O contexto Irrigação organiza os sistemas de irrigação da conta selecionada, permitindo cadastrar, consultar, alterar a identificação, arquivar, restaurar e remover registros individualmente. Aplica-se o modelo geral de permissões. Setores, filtros e automação são contextos autônomos; fertirrigação não integra este escopo.

Quando não houver nenhuma irrigação na conta, independentemente do estado, apresentar onboarding com orientação para cadastro, acesso ao conhecimento e à inclusão. Reavaliar na troca de conta e após remoção. Havendo registros, inclusive somente arquivados, apresentar gerenciamento. O onboarding não é funcionalidade independente, atividade ou convite formal.

Minhas irrigações apresenta cards com identificação, métodos consolidados sem duplicidade de todos os setores vinculados, quantidade de setores ativos e máximos independentes de vazão e pressão válidas de todos os setores, independentemente do estado. Métodos em ordem alfabética; omitir se inexistentes. Quantidade zero quando nenhum ativo e traço se indeterminável. Medidas em m³/h e kgf/cm², até duas casas decimais sem zeros desnecessários, traço se indisponíveis. Os máximos representam demandas de referência, não capacidade comprovada nem operação simultânea.

Agrupamentos Recentes, Ativas, Arquivadas e Todas; Recentes inicial, todos os registros por última movimentação cadastral decrescente, sem limite temporal ou quantitativo. Demais agrupamentos inicialmente por identificação A-Z, com personalização compartilhada A-Z, Z-A, movimentação mais recente ou mais antiga. Desempate por identificação A-Z. Recentes mantém ordem fixa e controle de ordenação desabilitado. Personalização dura o acesso corrente. Pesquisa em apresentação de listagem, limitada à conta e agrupamento, por identificação e métodos, correspondência total ou parcial sem distinção de caixa ou acentos. Compartilhar agrupamento e ordenação com Home; preservar termo ao alterar critérios e retornar dos detalhes; limpar ao retornar à Home. Grupos vazios e buscas sem resultados não acionam onboarding. Listagem mostra identificação e métodos. Inclusão disponível na Home de todos os grupos, não na pesquisa.

Inclusão individual a partir do onboarding, Home ou conclusão de inclusão anterior, sem copiar registros. Identificação obrigatória, até 40 caracteres, livre inclusive emojis, sem quebras ou controles, única na conta inclusive arquivados, comparação sem caixa, acentos e espaços externos; preservar grafia aparada. Quantidades iniciais: retenção 1–10 padrão 1, segurança 0–10 padrão 0, setores 1–99 padrão 1. Revisar os quatro campos antes de concluir, permitindo alterar cada um sem perder os demais. Cancelamento com confirmação se houve preenchimento ou alteração pelo usuário; descartar sem efeitos. Cadastro inicialmente Ativa. Emitir três solicitações independentes de inicialização, somente para quantidades positivas, atomicamente com o cadastro. A execução receptora não integra a conclusão. Em falha, nada efetivar, preservar dados, informar e permitir nova tentativa ou cancelamento sem duplicidade. Após sucesso: Guia dos próximos passos, Adicionar outra irrigação, Voltar para o início do app Irrigação, Voltar para minhas irrigações. Nova inclusão com padrões; retorno preserva grupo e ordem anteriores ou usa padrões na ausência deles.

Detalhes acessíveis pelo card ou opção Detalhes do menu; apresentam identificação e situação da automação (Não credenciada, Aguardando credenciamento, Credenciada, Descredenciada), obtida do contexto proprietário. Indisponibilidade não é quinto estado. Alterar identificação e Remover em ambos os estados; Arquivar em Ativa, Restaurar em Arquivada. Não apresentar estado cadastral como informação explícita nos detalhes. Alteração preserva unicidade. Quantidades iniciais não são editáveis aqui. Credenciamento ou recredenciamento exige irrigação ativa. Arquivamento impedido quando credenciada, aguardando credenciamento ou situação indisponível; ação visível desabilitada, sem explicação adicional específica do impedimento. Arquivar exige confirmação com identificação e consequências; restaurar não exige confirmação. Preservar estados individuais subordinados, restringindo uso operacional enquanto arquivada e restabelecendo elegibilidade conforme estado individual ao restaurar.

Remover permanece disponível em ambos os estados; impedir se houver registros vinculados, credenciamento vigente ou pendente, ou impossibilidade de verificar vínculos ou situação da automação. Informar conjuntamente impedimentos identificados antes da confirmação. Remoção sem cascata e sem recuperação funcional; confirmação identifica registro e consequência. Contextos subordinados devem permitir eliminar todos os vínculos conforme suas regras; mínimos de inclusão não são permanentes. Após remoção, reavaliar existência na conta, retornar à origem com critérios preservados se houver registros, senão onboarding. Alteração, arquivamento e restauração permanecem nos detalhes atualizados; comunicação simplificada de sucesso para essas operações e remoção. Retorno dos detalhes preserva origem e critérios. Última movimentação atualizada somente por inclusão, alteração de identificação, arquivamento e restauração. Não há consulta específica de histórico; observar auditoria geral aplicável. Não há operações coletivas, atividades ou convites formais.

## 2. Funcionalidades
| FUN proposta | Nome | Descrição | Superior | Tipo |
|---|---|---|---|---|
| FUN_IRR_IRRIGACAO | Irrigação | Contexto principal | Não se aplica | Agrupamento |
| FUN_IRR_GERENCIAR_IRRIGACOES | Gerenciar irrigações | Gerenciar registros e apresentações | FUN_IRR_IRRIGACAO | Gerenciamento |
| FUN_IRR_ADICIONAR_IRRIGACAO | Adicionar irrigação | Cadastrar uma irrigação | FUN_IRR_GERENCIAR_IRRIGACOES | Inclusão |
| FUN_IRR_DETALHES_IRRIGACAO | Consultar detalhes da irrigação | Consultar informações do registro | FUN_IRR_GERENCIAR_IRRIGACOES | Consulta |
| FUN_IRR_ALTERAR_IDENTIFICACAO | Alterar identificação | Modificar identificação | FUN_IRR_DETALHES_IRRIGACAO | Alteração |
| FUN_IRR_REMOVER_IRRIGACAO | Remover irrigação | Excluir registro | FUN_IRR_DETALHES_IRRIGACAO | Exclusão |
| FUN_IRR_ARQUIVAR_IRRIGACAO | Arquivar irrigação | Transferir para Arquivada | FUN_IRR_DETALHES_IRRIGACAO | Transição de estado |
| FUN_IRR_RESTAURAR_IRRIGACAO | Restaurar irrigação | Transferir para Ativa | FUN_IRR_DETALHES_IRRIGACAO | Transição de estado |

### Matriz de acionamento
| FUN origem | FUN acionada | RN |
|---|---|---|
| FUN_IRR_IRRIGACAO | FUN_IRR_GERENCIAR_IRRIGACOES | RN05 |
| FUN_IRR_IRRIGACAO | FUN_IRR_ADICIONAR_IRRIGACAO | RN02, RN11 |
| FUN_IRR_GERENCIAR_IRRIGACOES | FUN_IRR_ADICIONAR_IRRIGACAO | RN11–12 |
| FUN_IRR_GERENCIAR_IRRIGACOES | FUN_IRR_DETALHES_IRRIGACAO | RN70 |
| FUN_IRR_ADICIONAR_IRRIGACAO | FUN_IRR_ADICIONAR_IRRIGACAO | RN72–73 |
| FUN_IRR_DETALHES_IRRIGACAO | FUN_IRR_ALTERAR_IDENTIFICACAO | RN10 |
| FUN_IRR_DETALHES_IRRIGACAO | FUN_IRR_REMOVER_IRRIGACAO | RN36 |
| FUN_IRR_DETALHES_IRRIGACAO | FUN_IRR_ARQUIVAR_IRRIGACAO | RN29–30, RN89 |
| FUN_IRR_DETALHES_IRRIGACAO | FUN_IRR_RESTAURAR_IRRIGACAO | RN32 |

## 3. Campos e informações

### 3.1 Definição e ordenação lógica

Campos em ordem CP01–CP14. Atributos não pertinentes: Não se aplica.

#### CP01 — Identificação da irrigação

**Ordem:** 1. **Descrição:** Identificação da irrigação no contexto Irrigação.

**Título:** Identificação; **Pergunta:** Qual é a identificação da irrigação?; **Orientação:** Informe uma identificação que facilite o reconhecimento da irrigação.; **Natureza:** Texto; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** Sem padrão; **Opções:** —; **Unidade:** —; **Restrições:** Até 40 caracteres; texto livre com letras, números, espaços, pontuação, caracteres especiais e emojis; sem quebras de linha ou caracteres de controle; RN06–09.

#### CP02 — Estado cadastral

**Ordem:** 2. **Descrição:** Estado cadastral no contexto Irrigação.

**Título:** —; **Pergunta:** —; **Orientação:** —; **Natureza:** Seleção única; **Origem:** Obtida do cadastro; **Obrigatoriedade:** Obrigatória; **Padrão:** Ativa na inclusão; **Opções:** Ativa; Arquivada; **Unidade:** —; **Restrições:** RN19, RN24.

#### CP03 — Situação da integração com a automação

**Ordem:** 3. **Descrição:** Situação da integração com a automação no contexto Irrigação.

**Título:** Integração com a automação; **Pergunta:** —; **Orientação:** —; **Natureza:** Seleção única; **Origem:** Obtida de Automação; **Obrigatoriedade:** Obrigatória; indisponibilidade RN89; **Padrão:** —; **Opções:** Referenciadas de Automação: quatro situações RN26, com significado de negócio indicado naquela regra; fonte documental pendente; **Unidade:** —; **Restrições:** Indisponibilidade não é valor do domínio.

#### CP04 — Métodos de irrigação

**Ordem:** 4. **Descrição:** Métodos de irrigação no contexto Irrigação.

**Título:** Métodos de irrigação; **Pergunta:** —; **Orientação:** —; **Natureza:** Seleção múltipla; **Origem:** Calculada de Setores RN60; **Obrigatoriedade:** Opcional; **Padrão:** —; **Opções:** Referenciadas de Setores; **Unidade:** —; **Restrições:** Sem duplicatas; RN82.

#### CP05 — Quantidade de filtros de retenção para inicialização

**Ordem:** 5. **Descrição:** Quantidade de filtros de retenção para inicialização no contexto Irrigação.

**Título:** Filtros de retenção; **Pergunta:** Quantos filtros de retenção possui a irrigação?; **Orientação:** Informe a quantidade de filtros de retenção que deverão ser cadastrados inicialmente.; **Natureza:** Número inteiro; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** 1; **Opções:** —; **Unidade:** —; **Restrições:** 1 a 10.

#### CP06 — Quantidade de filtros de segurança para inicialização

**Ordem:** 6. **Descrição:** Quantidade de filtros de segurança para inicialização no contexto Irrigação.

**Título:** Filtros de segurança; **Pergunta:** Quantos filtros de segurança possui a irrigação?; **Orientação:** Informe a quantidade de filtros de segurança que deverão ser cadastrados inicialmente.; **Natureza:** Número inteiro; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** 0; **Opções:** —; **Unidade:** —; **Restrições:** 0 a 10.

#### CP07 — Quantidade de setores para inicialização

**Ordem:** 7. **Descrição:** Quantidade de setores para inicialização no contexto Irrigação.

**Título:** Setores; **Pergunta:** Quantos setores possui a irrigação?; **Orientação:** Informe a quantidade de setores que deverão ser cadastrados inicialmente.; **Natureza:** Número inteiro; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** 1; **Opções:** —; **Unidade:** —; **Restrições:** 1 a 99.

#### CP08 — Quantidade de setores ativos

**Ordem:** 8. **Descrição:** Quantidade de setores ativos no contexto Irrigação.

**Título:** Setores; **Pergunta:** —; **Orientação:** —; **Natureza:** Número inteiro; **Origem:** Calculada de Setores RN62; **Obrigatoriedade:** Opcional; **Padrão:** —; **Opções:** —; **Unidade:** —; **Restrições:** Mínimo 0.

#### CP09 — Vazão de trabalho

**Ordem:** 9. **Descrição:** Vazão de trabalho no contexto Irrigação.

**Título:** Vazão de trabalho; **Pergunta:** —; **Orientação:** —; **Natureza:** Medida; **Origem:** Calculada de Setores RN64; **Obrigatoriedade:** Opcional; **Padrão:** —; **Opções:** —; **Unidade:** m³/h; **Restrições:** Até 2 decimais na apresentação; RN69, RN81.

#### CP10 — Pressão de trabalho

**Ordem:** 10. **Descrição:** Pressão de trabalho no contexto Irrigação.

**Título:** Pressão de trabalho; **Pergunta:** —; **Orientação:** —; **Natureza:** Medida; **Origem:** Calculada de Setores RN65; **Obrigatoriedade:** Opcional; **Padrão:** —; **Opções:** —; **Unidade:** kgf/cm²; **Restrições:** Até 2 decimais na apresentação; RN69, RN81.

#### CP11 — Data e hora da última movimentação cadastral

**Ordem:** 11. **Descrição:** Data e hora da última movimentação cadastral no contexto Irrigação.

**Título:** —; **Pergunta:** —; **Orientação:** —; **Natureza:** Data e hora; **Origem:** Obtida dos movimentos cadastrais; **Obrigatoriedade:** Obrigatória; **Padrão:** Momento da inclusão; **Opções:** —; **Unidade:** —; **Restrições:** Data e hora válidas; RN52.

#### CP12 — Agrupamento

**Ordem:** 12. **Descrição:** Agrupamento no contexto Irrigação.

**Título:** Agrupamento; **Pergunta:** Qual agrupamento deseja visualizar?; **Orientação:** —; **Natureza:** Seleção única; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** Recentes; **Opções:** Recentes; Ativas; Arquivadas; Todas; **Unidade:** —; **Restrições:** Uma opção.

#### CP13 — Ordenação

**Ordem:** 13. **Descrição:** Ordenação no contexto Irrigação.

**Título:** Ordenação; **Pergunta:** Como deseja ordenar as irrigações?; **Orientação:** —; **Natureza:** Seleção única; **Origem:** Informada; **Obrigatoriedade:** Obrigatória; **Padrão:** Condicional RN45–46; **Opções:** Identificação A-Z; Z-A; última movimentação mais recente; mais antiga; **Unidade:** —; **Restrições:** RN45–50.

#### CP14 — Termo de pesquisa

**Ordem:** 14. **Descrição:** Termo de pesquisa no contexto Irrigação.

**Título:** Pesquisa; **Pergunta:** Qual irrigação deseja localizar?; **Orientação:** —; **Natureza:** Texto; **Origem:** Informada; **Obrigatoriedade:** Opcional; **Padrão:** Vazio; **Opções:** —; **Unidade:** —; **Restrições:** Sem quebras ou caracteres de controle.

### 3.2 Matriz de aplicabilidade

P: preenchimento; E: edição; V: visualização; A: automático; —: não se aplica.
| CP / título | FUN_IRR_IRRIGACAO — Irrigação / Entrada | FUN_IRR_GERENCIAR_IRRIGACOES — Gerenciar irrigações / Home | FUN_IRR_GERENCIAR_IRRIGACOES — Gerenciar irrigações / Pesquisa | FUN_IRR_ADICIONAR_IRRIGACAO — Adicionar irrigação / Preenchimento | FUN_IRR_ADICIONAR_IRRIGACAO — Adicionar irrigação / Revisão | FUN_IRR_ADICIONAR_IRRIGACAO — Adicionar irrigação / Efetivação | FUN_IRR_DETALHES_IRRIGACAO — Consultar detalhes da irrigação / Detalhes | FUN_IRR_ALTERAR_IDENTIFICACAO — Alterar identificação / Alteração | FUN_IRR_REMOVER_IRRIGACAO — Remover irrigação / Remoção — confirmação e efetivação | FUN_IRR_ARQUIVAR_IRRIGACAO — Arquivar irrigação / Arquivamento — confirmação e efetivação | FUN_IRR_RESTAURAR_IRRIGACAO — Restaurar irrigação / Restauração |
|---|---|---|---|---|---|---|---|---|---|---|---|
| CP01 — Identificação | — | V | V | P | V (RN16) | A | V | E | V (RN90) | V (RN90) | — |
| CP02 — Estado cadastral | — | A | A | — | — | A | A | — | A | A | A |
| CP03 — Integração com a automação | — | — | — | — | — | — | A+V (RN89) | — | A | A | — |
| CP04 — Métodos de irrigação | — | A+V (RN61) | A+V (RN61) | — | — | — | — | — | — | — | — |
| CP05 — Filtros de retenção | — | — | — | A+P | V (RN16) | A | — | — | — | — | — |
| CP06 — Filtros de segurança | — | — | — | A+P | V (RN16) | A | — | — | — | — | — |
| CP07 — Setores | — | — | — | A+P | V (RN16) | A | — | — | — | — | — |
| CP08 — Setores | — | A+V | — | — | — | — | — | — | — | — | — |
| CP09 — Vazão de trabalho | — | A+V | — | — | — | — | — | — | — | — | — |
| CP10 — Pressão de trabalho | — | A+V | — | — | — | — | — | — | — | — | — |
| CP11 — Data e hora da última movimentação cadastral | — | A | A | — | — | A | — | A | — | A | A |
| CP12 — Agrupamento | — | A+P | A+P | — | — | — | — | — | — | — | — |
| CP13 — Ordenação | — | A em Recentes; A+P nos demais (RN45–50) | A em Recentes; A+P nos demais (RN45–50) | — | — | — | — | — | — | — | — |
| CP14 — Pesquisa | — | — | P | — | — | — | — | — | — | — | — |

Na revisão, V (RN16) permite retornar ao preenchimento individual correspondente, sem editar diretamente na manifestação de revisão. Na efetivação, A para CP01 e CP05–CP07 representa obtenção das informações já validadas, sem reaplicar padrões. Para CP01 em remoção e arquivamento, V (RN90) refere-se exclusivamente à confirmação; CP03 e CP02 são obtidos para avaliar as condições pertinentes.

### 3.3 Matriz de dependências
| Origem | Dependente | Consequência |
|---|---|---|
| CP12 | CP13 | Reavaliação de aplicabilidade; preservar personalização dos demais grupos quando Recentes estiver selecionado (RN45–50). |

## 4. Regras de negócio

### 4.1 Definição das regras

**RN01 — Isolamento por conta.** Restringir informações e operações à conta selecionada.


**RN02 — Disponibilidade do onboarding.** Apresentar somente se não houver registros na conta, inclusive arquivados.


**RN03 — Reavaliação da entrada.** Reavaliar existência na troca de conta e após remoção.


**RN04 — Natureza do onboarding.** Comportamento de entrada, sem FUN, atividade ou convite formal próprio.


**RN05 — Gerenciamento disponível.** Havendo qualquer registro, apresentar gerenciamento.


**RN06 — Unicidade da identificação.** Identificação única na conta, inclusive arquivados, na inclusão e alteração.


**RN07 — Comparação da identificação.** Ignorar caixa, acentos e espaços externos na comparação.


**RN08 — Preservação da identificação.** Preservar grafia informada, aparando espaços externos.


**RN09 — Identificação obrigatória.** Não aceitar vazio ou apenas espaços; observar CP01.


**RN10 — Alteração da identificação.** Permitir em ambos os estados, observando unicidade.


**RN11 — Origens da inclusão.** Onboarding, Home ou conclusão de inclusão anterior; não pesquisa.


**RN12 — Disponibilidade da inclusão.** Disponível em todos os agrupamentos da Home.


**RN13 — Quantidades de inicialização.** Validar CP05–07 conforme limites e padrões definidos.


**RN14 — Independência das quantidades.** Quantidades iniciais não são editáveis posteriormente neste contexto.


**RN15 — Revisão obrigatória.** Revisar quatro campos antes de concluir.


**RN16 — Alteração durante a revisão.** Permitir alterar cada campo preservando os demais.


**RN17 — Cancelamento da inclusão.** Confirmar se houve preenchimento ou alteração pelo usuário; padrões automáticos não contam.


**RN18 — Descarte da inclusão.** Cancelar sem cadastro ou eventos.


**RN19 — Estado cadastral inicial.** Atribuir Ativa na inclusão.


**RN20 — Solicitação de inicialização.** Emitir eventos da seção 9 conforme quantidades.


**RN21 — Condição de emissão.** Emitir somente quando quantidade correspondente for positiva.


**RN22 — Atomicidade da inclusão.** Cadastro e emissão de todos os eventos aplicáveis na mesma transação; falha em qualquer operação impede todas.


**RN23 — Independência dos receptores.** Conclusão não depende da execução posterior dos receptores.


**RN24 — Estados cadastrais.** Ativa e Arquivada; remoção não é estado.


**RN25 — Independência operacional.** Estado cadastral não comprova prontidão operacional.


**RN26 — Situação da automação.** Obter de Automação as situações referenciadas: Não credenciada (processo não iniciado), Aguardando credenciamento (processo iniciado e não concluído), Credenciada (credenciamento concluído e vigente), Descredenciada (credenciamento anteriormente estabelecido e encerrado). Os significados são referências de negócio discutidas, sujeitas à conferência no contexto proprietário, que define as transições.


**RN27 — Responsabilidade pelo credenciamento.** Automação define e gerencia suas transições.


**RN28 — Disponibilidade do credenciamento.** Condição a ser observada pelo contexto Automação: exigir irrigação ativa para iniciar credenciamento ou recredenciamento; se arquivada, restaurar antes. Não constitui operação executada por FUN deste PRD.


**RN29 — Disponibilidade do arquivamento.** Somente Ativa; manter ação visível quando impedida.


**RN30 — Impedimento de arquivamento.** Desabilitar se Credenciada ou Aguardando credenciamento; sem explicação adicional específica.


**RN31 — Confirmação do arquivamento.** Confirmar após verificar impedimentos.


**RN32 — Disponibilidade da restauração.** Somente Arquivada, sem confirmação.


**RN33 — Preservação dos estados subordinados.** Não alterar estados individuais ao arquivar ou restaurar.


**RN34 — Restrição operacional.** Restringir uso operacional dos vinculados enquanto irrigação arquivada.


**RN35 — Restabelecimento operacional.** Restaurar elegibilidade conforme estado individual.


**RN36 — Disponibilidade da remoção.** Disponível em ambos os estados; validar ao acionar.


**RN37 — Impedimento por registros vinculados.** Impedir remoção se existirem registros subordinados.


**RN38 — Impedimento pela automação.** Impedir remoção se Credenciada ou Aguardando credenciamento.


**RN39 — Avaliação dos impedimentos.** Avaliar todas as condições e comunicar conjuntamente impedimentos identificados.


**RN40 — Confirmação da remoção.** Confirmar somente após verificar impedimentos.


**RN41 — Independência da remoção subordinada.** Sem cascata; remover vinculados nos contextos proprietários.


**RN42 — Limites de inicialização.** Mínimos e máximos de CP05–07 não são limites permanentes; contextos subordinados devem contemplar eliminação de todos os vínculos conforme suas regras.


**RN43 — Abrangência dos agrupamentos.** Recentes e Todas incluem ambos os estados; Ativas e Arquivadas filtram estado.


**RN44 — Agrupamento inicial.** Recentes na ausência de seleção anterior aplicável.


**RN45 — Ordenação de Recentes.** Última movimentação decrescente, sem limite de tempo ou quantidade.


**RN46 — Ordenação padrão.** Demais grupos por identificação A-Z.


**RN47 — Ordenação personalizada.** Quatro opções de CP13 nos grupos não Recentes.


**RN48 — Compartilhamento da ordenação.** Compartilhar personalização entre Ativas, Arquivadas e Todas; preservar ao passar por Recentes.


**RN49 — Indisponibilidade da personalização.** Ordenar visível desabilitado em Recentes.


**RN50 — Reinicialização da ordenação.** Restaurar padrão em novo acesso; não em retorno de operação.


**RN51 — Compartilhamento entre apresentações.** Home e pesquisa compartilham agrupamento e ordenação.


**RN52 — Última movimentação cadastral.** Atualizar CP11 somente quando efetivadas a inclusão, alteração de identificação, arquivamento ou restauração; não atualizar em operações não concluídas, consultas ou alterações externas.


**RN53 — Abrangência da pesquisa.** Restringir à conta e agrupamento corrente.


**RN54 — Informações pesquisáveis.** Somente CP01 e CP04.


**RN55 — Correspondência textual.** Total ou parcial, ignorando caixa e acentos.


**RN56 — Preservação do termo.** Preservar o termo ao alterar agrupamento, ordenação ou retornar dos detalhes; atualizar resultados conforme conta, agrupamento, ordenação e termo vigentes. Alterar ou limpar o termo atualiza os resultados sem alterar agrupamento ou ordenação; termo vazio apresenta todos os registros do agrupamento.


**RN57 — Reinicialização do termo.** Limpar ao retornar à Home ou iniciar nova pesquisa; termo vazio mostra todo grupo.


**RN58 — Ausência de resultados.** Informar ausência, preservar critérios e permitir alteração ou limpeza.


**RN59 — Agrupamento vazio.** Preservar grupo, informar ausência e manter ações aplicáveis; não onboarding.


**RN60 — Consolidação dos métodos.** Consolidar métodos configurados de todos os setores vinculados sem duplicatas, independentemente do estado.


**RN61 — Ausência de métodos.** Omitir informação se nenhum configurado; não indicar setores sem configuração.


**RN62 — Quantidade de setores ativos.** Contar somente setores ativos atualmente vinculados.


**RN63 — Ausência ou indisponibilidade da quantidade.** Zero se nenhum ativo; traço se indeterminável.


**RN64 — Vazão de trabalho.** Máximo válido de vazão entre todos os setores vinculados, independentemente do estado.


**RN65 — Pressão de trabalho.** Máximo válido de pressão entre todos os setores vinculados, independentemente do estado.


**RN66 — Independência dos cálculos.** Calcular máximos separadamente, mesmo se provenientes de setores distintos.


**RN67 — Indisponibilidade das medidas.** Traço para cada medida sem valor válido, preservando título.


**RN68 — Significado das medidas.** Demandas de referência, não capacidade comprovada ou operação simultânea.


**RN69 — Apresentação das medidas.** Unidades CP09–10; até duas casas decimais, sem zeros desnecessários; arredondar apenas apresentação.


**RN70 — Acesso aos detalhes.** Card ou opção Detalhes do menu acionam mesma FUN.


**RN71 — Representação do estado.** Não apresentar estado explicitamente nos detalhes; ações Arquivar ou Restaurar conforme estado.


**RN72 — Conclusão da inclusão.** Após sucesso apresentar guia, adicionar outra, voltar início e voltar minhas irrigações.


**RN73 — Nova inclusão consecutiva.** Iniciar com padrões sem reaproveitar dados.


**RN74 — Retorno ao início.** Retornar ao início do aplicativo Irrigação, não SuperApp.


**RN75 — Continuidade do gerenciamento.** Preservar origem, grupo, ordem e termo quando aplicável ao retornar de detalhes ou cancelar; atualizar registros; retorno da inclusão à Home preserva grupo e ordem ou padrões.


**RN76 — Permanência nos detalhes.** Após alteração, arquivamento ou restauração, permanecer nos detalhes atualizados.


**RN77 — Continuidade após remoção.** Reavaliar existência na conta; retornar à origem com critérios preservados se houver registros, senão onboarding.


**RN78 — Comunicação simplificada.** Comunicar sucesso de alteração, remoção, arquivamento e restauração sem ações adicionais.


**RN79 — Operações exclusivamente individuais.** Não oferecer operações coletivas.


**RN80 — Independência das novas inclusões.** Não duplicar nem usar registro existente como modelo.


**RN81 — Validade das medidas de origem.** Considerar critérios de validade definidos por Setores.


**RN82 — Ordenação dos métodos consolidados.** Ordem alfabética crescente por denominação.


**RN83 — Desempate da ordenação.** Em empate de movimentação, identificação A-Z.


**RN84 — Indisponibilidade da verificação de vínculos.** Impedir remoção quando não for possível verificar vínculos.


**RN85 — Modelo geral de permissões.** Observar permissões gerais por conta e FUN, sem restrições próprias adicionais.


**RN86 — Preservação de informações históricas.** Sem consulta específica de histórico; observar auditoria geral aplicável e preservar CP11.


**RN87 — Irreversibilidade funcional da remoção.** Não oferecer recuperação de irrigação removida.


**RN88 — Recuperação da inclusão não concluída.** Comunicar falha, preservar dados, permitir nova tentativa ou cancelamento, sem duplicidade ou sucesso indevido; observar RN22.


**RN89 — Indisponibilidade da situação da automação.** Informar indisponibilidade nos detalhes, impedir conclusão da remoção e desabilitar arquivamento quando aplicável; não presumir estado. As condições de alteração e restauração permanecem disciplinadas por RN10 e RN32, sem impedimento adicional decorrente desta indisponibilidade.


**RN90 — Informações necessárias às confirmações.** Arquivar e remover: identificação e consequências, incluindo reversibilidade ou ausência dela; cancelar inclusão: consequência do descarte.


### 4.2 Matriz de aplicabilidade

S: aplicável; C: condicional; —: não se aplica.
| RN | FUN_IRR_IRRIGACAO — Irrigação | FUN_IRR_GERENCIAR_IRRIGACOES — Gerenciar irrigações | FUN_IRR_ADICIONAR_IRRIGACAO — Adicionar irrigação | FUN_IRR_DETALHES_IRRIGACAO — Consultar detalhes da irrigação | FUN_IRR_ALTERAR_IDENTIFICACAO — Alterar identificação | FUN_IRR_REMOVER_IRRIGACAO — Remover irrigação | FUN_IRR_ARQUIVAR_IRRIGACAO — Arquivar irrigação | FUN_IRR_RESTAURAR_IRRIGACAO — Restaurar irrigação |
|---|---|---|---|---|---|---|---|---|
| RN01 | S | S | S | S | S | S | S | S |
| RN02 | C | — | — | — | — | — | — | — |
| RN03 | S | — | — | — | — | S | — | — |
| RN04 | S | — | — | — | — | — | — | — |
| RN05 | C | S | — | — | — | — | — | — |
| RN06 | — | — | S | — | S | — | — | — |
| RN07 | — | — | S | — | S | — | — | — |
| RN08 | — | — | S | — | S | — | — | — |
| RN09 | — | — | S | — | S | — | — | — |
| RN10 | — | — | — | S | S | — | — | — |
| RN11 | S | S | S | — | — | — | — | — |
| RN12 | — | S | — | — | — | — | — | — |
| RN13 | — | — | S | — | — | — | — | — |
| RN14 | — | — | S | S | S | — | — | — |
| RN15 | — | — | S | — | — | — | — | — |
| RN16 | — | — | S | — | — | — | — | — |
| RN17 | — | — | C | — | — | — | — | — |
| RN18 | — | — | C | — | — | — | — | — |
| RN19 | — | — | S | — | — | — | — | — |
| RN20 | — | — | S | — | — | — | — | — |
| RN21 | — | — | C | — | — | — | — | — |
| RN22 | — | — | S | — | — | — | — | — |
| RN23 | — | — | S | — | — | — | — | — |
| RN24 | — | S | S | S | S | S | S | S |
| RN25 | — | S | S | S | — | — | S | S |
| RN26 | — | — | — | S | — | S | S | — |
| RN27 | — | — | — | S | — | — | — | — |
| RN28 | — | — | — | — | — | — | — | — |
| RN29 | — | — | — | C | — | — | C | — |
| RN30 | — | — | — | C | — | — | C | — |
| RN31 | — | — | — | — | — | — | C | — |
| RN32 | — | — | — | C | — | — | — | C |
| RN33 | — | — | — | — | — | — | S | S |
| RN34 | — | — | — | — | — | — | S | — |
| RN35 | — | — | — | — | — | — | — | S |
| RN36 | — | — | — | S | — | S | — | — |
| RN37 | — | — | — | — | — | C | — | — |
| RN38 | — | — | — | — | — | C | — | — |
| RN39 | — | — | — | — | — | S | — | — |
| RN40 | — | — | — | — | — | C | — | — |
| RN41 | — | — | — | — | — | S | — | — |
| RN42 | — | — | S | — | — | S | — | — |
| RN43 | — | S | — | — | — | — | — | — |
| RN44 | — | S | — | — | — | — | — | — |
| RN45 | — | C | — | — | — | — | — | — |
| RN46 | — | C | — | — | — | — | — | — |
| RN47 | — | C | — | — | — | — | — | — |
| RN48 | — | C | — | — | — | — | — | — |
| RN49 | — | C | — | — | — | — | — | — |
| RN50 | — | C | — | — | — | — | — | — |
| RN51 | — | S | — | — | — | — | — | — |
| RN52 | — | — | S | — | S | — | S | S |
| RN53 | — | C | — | — | — | — | — | — |
| RN54 | — | C | — | — | — | — | — | — |
| RN55 | — | C | — | — | — | — | — | — |
| RN56 | — | C | — | C | — | — | — | — |
| RN57 | — | C | — | — | — | — | — | — |
| RN58 | — | C | — | — | — | — | — | — |
| RN59 | — | C | — | — | — | — | — | — |
| RN60 | — | S | — | — | — | — | — | — |
| RN61 | — | C | — | — | — | — | — | — |
| RN62 | — | S | — | — | — | — | — | — |
| RN63 | — | C | — | — | — | — | — | — |
| RN64 | — | S | — | — | — | — | — | — |
| RN65 | — | S | — | — | — | — | — | — |
| RN66 | — | S | — | — | — | — | — | — |
| RN67 | — | C | — | — | — | — | — | — |
| RN68 | — | S | — | — | — | — | — | — |
| RN69 | — | S | — | — | — | — | — | — |
| RN70 | — | S | — | S | — | — | — | — |
| RN71 | — | — | — | S | — | — | — | — |
| RN72 | — | — | S | — | — | — | — | — |
| RN73 | — | — | C | — | — | — | — | — |
| RN74 | — | — | C | — | — | — | — | — |
| RN75 | — | S | C | C | — | — | — | — |
| RN76 | — | — | — | — | S | — | S | S |
| RN77 | — | — | — | — | — | S | — | — |
| RN78 | — | — | — | — | S | S | S | S |
| RN79 | — | — | S | — | S | S | S | S |
| RN80 | — | — | S | — | — | — | — | — |
| RN81 | — | S | — | — | — | — | — | — |
| RN82 | — | S | — | — | — | — | — | — |
| RN83 | — | C | — | — | — | — | — | — |
| RN84 | — | — | — | — | — | C | — | — |
| RN85 | S | S | S | S | S | S | S | S |
| RN86 | — | S | S | S | S | S | S | S |
| RN87 | — | — | — | — | — | S | — | — |
| RN88 | — | — | C | — | — | — | — | — |
| RN89 | — | — | — | C | — | C | C | — |
| RN90 | — | — | C | — | — | C | C | — |

## 5. Relacionamentos com outros contextos de negócio

FUN principais externas pendentes de identificação no catálogo. As origens abaixo são dependências documentais futuras ou referências documentais existentes com FUN não confirmada; não constituem FUN registradas. A vinculação definitiva exige identificação da origem conforme NOR-APP-0015, item 4.6.
| Contexto | FUN principal | Finalidade e informações | FUN envolvidas (referência à seção 2) | RN |
|---|---|---|---|---|
| Contas | FUN pendente; PRD-APP-0001 e PRD-APP-0002 | Conta elegível, seleção e alternância; PRD-APP-0002 RN-003, RN-009, RN-011, RN-013 e RN-014 | Todas | RN01–03, RN05–06 |
| Automação | Pendente | CP03, condições impeditivas; RN28 aplicada externamente por Automação ao iniciar credenciamento ou recredenciamento | F04, F06, F07 | RN26–30, RN38, RN89 |
| Setores | Pendente | CP07, CP04, CP08–10, vínculos e estados | F02, F03, F06–08 | RN13–14, RN20–23, RN33–35, RN37, RN41–42, RN60–69, RN81–84 |
| Filtros de retenção | Pendente | CP05, vínculos e estados | F03, F06–08 | RN13–14, RN20–23, RN33–35, RN37, RN41–42, RN84 |
| Filtros de segurança | Pendente | CP06, vínculos e estados | F03, F06–08 | RN13–14, RN20–23, RN33–35, RN37, RN41–42, RN84 |

Modelo geral de permissões: Controle de Autorizações, identificado no PRD-APP-0001, seção 3 (responsabilidades externas); FUN e documento proprietário pendentes de confirmação (RN85).

## 6. Base de conhecimento

As referências pretendidas não representam BCOs existentes confirmadas; sua vinculação permanece condicionada à identificação no CST (NOR-APP-0015, 4.7; NOR-APP-0007, 2.2).

### 6.1 Base de conhecimento do contexto de negócio

F01 — Definição própria: BCO_IRR_IRRIGACAO; explicar finalidade, abrangência e relações do contexto; F01, RN01–05, RN24–25.

### 6.2 Base de conhecimento dos campos
| CP | Classificação | Constante proposta ou referência | Finalidade |
|---|---|---|---|
| CP01 | Sem definição | — | — |
| CP02 | Sem definição | — | — |
| CP03 | Definição referenciada — pendente de formalização | Automação — BCO não identificada | Situação da integração |
| CP04 | Definição referenciada — pendente de formalização | Setores — BCO não identificada | Métodos de irrigação |
| CP05 | Própria | BCO_IRR_QUANTIDADE_FILTROS_RETENCAO | Finalidade da quantidade inicial de retenção, distinta da quantidade posterior; F03, RN13–14, RN20–23, RN42 |
| CP06 | Própria | BCO_IRR_QUANTIDADE_FILTROS_SEGURANCA | Finalidade da quantidade inicial de segurança, inclusive zero; F03, RN13–14, RN20–23, RN42 |
| CP07 | Própria | BCO_IRR_QUANTIDADE_SETORES_INICIALIZACAO | Distinguir quantidade inicial de quantidade ativa; F03, RN13–14, RN20–23, RN42, RN62 |
| CP08 | Sem definição | — | — |
| CP09 | Própria | BCO_IRR_VAZAO_TRABALHO | Origem, unidade, interpretação e limitações do máximo de vazão; F02, RN64, RN66–69, RN81 |
| CP10 | Própria | BCO_IRR_PRESSAO_TRABALHO | Origem, unidade, interpretação e limitações do máximo de pressão; F02, RN65–69, RN81 |
| CP11 | Sem definição | — | — |
| CP12 | Sem definição | — | — |
| CP13 | Sem definição | — | — |
| CP14 | Sem definição | — | — |

### 6.3 Base de conhecimento das funcionalidades subordinadas
| FUN | Classificação | Constante | Finalidade |
|---|---|---|---|
| FUN_IRR_GERENCIAR_IRRIGACOES | Sem definição | — | — |
| FUN_IRR_ADICIONAR_IRRIGACAO | Própria | BCO_IRR_ADICIONAR_IRRIGACAO | Cadastro, inicialização e próximos passos; reutilizar no onboarding e guia se editorialmente adequado; F01/F03, RN02, RN11–23, RN72–75, RN88 |
| FUN_IRR_DETALHES_IRRIGACAO | Sem definição | — | — |
| FUN_IRR_ALTERAR_IDENTIFICACAO | Sem definição | — | — |
| FUN_IRR_REMOVER_IRRIGACAO | Própria | BCO_IRR_REMOVER_IRRIGACAO | Impedimentos, remoção prévia de vínculos, indisponibilidade e irreversibilidade; F06, RN36–42, RN84, RN87, RN89–90 |
| FUN_IRR_ARQUIVAR_IRRIGACAO | Própria | BCO_IRR_ARQUIVAR_IRRIGACAO | Condições, indisponibilidade e consequências operacionais; F07, RN29–31, RN33–34, RN89–90 |
| FUN_IRR_RESTAURAR_IRRIGACAO | Própria | BCO_IRR_RESTAURAR_IRRIGACAO | Restabelecimento da elegibilidade operacional conforme estados individuais; F08, RN32–35 |

## 7. Recursos visuais

As referências externas pretendidas não representam recursos existentes confirmados; a identificação definitiva depende do CST (NOR-APP-0015, 4.8; NOR-APP-0005).

### 7.1 Ícones de identificação
| FUN | Classificação | Recurso | Finalidade / base |
|---|---|---|---|
| FUN_IRR_IRRIGACAO | Própria | ICO_IRR_IRRIGACAO | Representar o contexto Irrigação e identificar seu gerenciamento; sem base; F01/F02 |
| FUN_IRR_GERENCIAR_IRRIGACOES | Referenciada interna | ICO_IRR_IRRIGACAO | Reutilizar ícone principal |
| FUN_IRR_ADICIONAR_IRRIGACAO | Própria derivada | ICO_IRR_ADICIONAR_IRRIGACAO | Identificar a ação de adicionar irrigação; variante do ícone base ICO_IRR_IRRIGACAO, preservando sua identidade e distinguindo a ação de inclusão; F03, RN11–12 |
| FUN_IRR_DETALHES_IRRIGACAO | Própria | ICO_APP_DETALHES | Consultar detalhes da irrigação |
| FUN_IRR_ALTERAR_IDENTIFICACAO | Própria | ICO_APP_ALTERAR_IDENTIFICACAO | Alterar identificação |
| FUN_IRR_REMOVER_IRRIGACAO | Própria | ICO_APP_REMOVER | Remover irrigação |
| FUN_IRR_ARQUIVAR_IRRIGACAO | Própria | ICO_APP_ARQUIVAR | Arquivar irrigação |
| FUN_IRR_RESTAURAR_IRRIGACAO | Própria | ICO_APP_RESTAURAR | Restaurar irrigação |

Os cinco ícones APP acima são de aplicação geral, definidos neste PRD para as ações F04–F08 nos detalhes; sem recurso base indicado. A disponibilidade da ação não altera o desenho.

### 7.2 Recursos visuais complementares
| Categoria | Classificação | Recurso | Vinculação e finalidade |
|---|---|---|---|
| ILU | Própria | ILU_IRR_CADASTRAR_IRRIGACAO | F01/F03: ilustrar a organização inicial do sistema de irrigação, setores e filtros para o cadastro, sem sugerir prontidão operacional; sem base; RN02, RN04, RN11, RN13, RN25 |
| ICO | Definição referenciada — pendente de formalização | Pendente — Setores | F02/CP08: setores ativos |
| ICO | Própria | ICO_IRR_VAZAO | F02/CP09: vazão consolidada |
| ICO | Própria | ICO_IRR_PRESSAO | F02/CP10: pressão consolidada |
| FOT | Sem definição | — | Não se aplica |

Os ícones próprios de vazão e pressão representam as respectivas grandezas nos cards de F02, sem recurso base indicado.

Recursos gerais de interação: reutilizar sistema visual para pesquisa, ordenação, menu, acesso, retorno, informação, adição, redução e sucesso; necessidade de referências individuais pendente de auditoria. Disponibilidade não cria variante de desenho.

### 7.3 Registro transversal de dependências futuras (D193)

As dependências abaixo são documentais; a resolução exige constituição ou identificação da constante pelo contexto responsável, conferência de correspondência e vinculação posterior conforme NOR-APP-0015 v1.1, seções 7 e 8. Não se atribui constante oficial fictícia.

| Contexto responsável | Elemento | Vinculação e finalidade |
|---|---|---|
| Contas | FUN principal | Seção 5; PRD-APP-0001/0002; conta elegível e seleção |
| Controle de Autorizações | FUN principal | Seção 5; RN85; permissões |
| Automação | FUN principal | Seção 5; CP03 e impedimentos |
| Automação | BCO situação da integração | CP03; esclarecer situação |
| Setores | FUN principal | Seção 5; vínculos, estados e medidas |
| Setores | BCO métodos de irrigação | CP04; esclarecer métodos |
| Setores | ICO setores | F02/CP08; representar setores ativos |
| Filtros de retenção | FUN principal | Seção 5; CP05 e vínculos |
| Filtros de segurança | FUN principal | Seção 5; CP06 e vínculos |

## 8. Atividades e convites

Não se aplica. Nenhuma funcionalidade selecionada. Onboarding não constitui atividade ou convite formal.

## 9. Eventos de negócio

### 9.1 Eventos emitidos
| EVT proposta | Nome e descrição | FUN emissora | Condição | Informações |
|---|---|---|---|---|
| EVT_IRR_SOLICITACAO_CRIACAO_SETORES | Solicitação de criação de setores: comunicar necessidade de inicialização | FUN_IRR_ADICIONAR_IRRIGACAO | Efetivação da inclusão e CP07 superior a zero (RN20–23) | Referência à irrigação cadastrada e CP07 |
| EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_RETENCAO | Solicitação de criação de filtros de retenção: comunicar necessidade de inicialização | FUN_IRR_ADICIONAR_IRRIGACAO | Efetivação da inclusão e CP05 superior a zero (RN20–23) | Referência à irrigação cadastrada e CP05 |
| EVT_IRR_SOLICITACAO_CRIACAO_FILTROS_SEGURANCA | Solicitação de criação de filtros de segurança: comunicar necessidade de inicialização | FUN_IRR_ADICIONAR_IRRIGACAO | Efetivação da inclusão e CP06 superior a zero (RN20–23) | Referência à irrigação cadastrada e CP06 |

### 9.2 Eventos recebidos

Não se aplica. Nenhuma funcionalidade selecionada.
