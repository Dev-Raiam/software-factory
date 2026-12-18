# Registros de decisão de arquitetura (ADRs)

Decisões transversais e duradouras do serviço, no modelo MADR em português (`template.md`). Regras em
`docs/constituicao.md`, seção "Decisões de arquitetura (ADRs)". A fábrica cria ADRs como `Proposto`; só uma pessoa
os passa a `Aceito` ou `Rejeitado`.

| ADR | Título | Status | Data |
|---|---|---|---|
| [ADR-0001](0001-mecanismos-tecnicos-proprios-em-infra.md) | Implementar os mecanismos técnicos próprios em Infra | Aceito | 18/12/2026 |
| [ADR-0002](0002-integrar-com-outros-contextos-por-http-resiliente.md) | Integrar com outros contextos por HTTP com resiliência padronizada | Aceito | 18/12/2026 |
| [ADR-0003](0003-usar-sql-server-localdb-nos-testes-de-integracao.md) | Usar SQL Server LocalDB nos testes de integração no lugar de Testcontainers | Proposto | 18/12/2026 |
| [ADR-0004](0004-gravar-eventos-de-integracao-num-outbox-transacional.md) | Gravar eventos de integração num Outbox transacional e publicá-los em segundo plano | Proposto | 18/12/2026 |
