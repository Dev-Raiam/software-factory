using System.Text.Json;
using System.Text.Json.Nodes;
using Irrigacao.Api.Domain.Entities.Irrigacao;
using Irrigacao.Api.Domain.Events;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Events;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Integracao.Tests.Contrato;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public sealed class IrrigacoesContratoTests
{
    private static readonly JsonSerializerOptions Indentado = new() { WriteIndented = true };
    private static readonly DateTimeOffset Momento = new(2026, 3, 1, 12, 30, 15, TimeSpan.Zero);
    private static readonly Guid EventoId = Guid.Parse("6f1c2b7e-3d4a-4b8e-9c1f-2a3b4c5d6e7f");
    private static readonly Guid IrrigacaoId = Guid.Parse("0a1b2c3d-4e5f-4a6b-8c7d-9e0f1a2b3c4d");
    private static readonly Guid ContaId = Guid.Parse("1b2c3d4e-5f6a-4b7c-8d9e-0f1a2b3c4d5e");

    [Fact]
    public void Evento_de_solicitacao_de_criacao_de_setores_confere_com_o_snapshot() =>
        ConferirEvento(
            nameof(SolicitacaoCriacaoSetores),
            new SolicitacaoCriacaoSetores(Momento)
            {
                Id = EventoId,
                IrrigacaoId = IrrigacaoId,
                ContaId = ContaId,
                Quantidade = 3,
            }
        );

    [Fact]
    public void Evento_de_solicitacao_de_criacao_de_filtros_de_retencao_confere_com_o_snapshot() =>
        ConferirEvento(
            nameof(SolicitacaoCriacaoFiltrosRetencao),
            new SolicitacaoCriacaoFiltrosRetencao(Momento)
            {
                Id = EventoId,
                IrrigacaoId = IrrigacaoId,
                ContaId = ContaId,
                Quantidade = 2,
            }
        );

    [Fact]
    public void Evento_de_solicitacao_de_criacao_de_filtros_de_seguranca_confere_com_o_snapshot() =>
        ConferirEvento(
            nameof(SolicitacaoCriacaoFiltrosSeguranca),
            new SolicitacaoCriacaoFiltrosSeguranca(Momento)
            {
                Id = EventoId,
                IrrigacaoId = IrrigacaoId,
                ContaId = ContaId,
                Quantidade = 1,
            }
        );

    [Fact]
    public void Resumo_da_irrigacao_confere_com_o_snapshot_e_nao_expoe_o_id_interno()
    {
        var resumo = new Resumo(IrrigacaoId, "Pivô Norte", EstadoCadastral.Ativa, Momento);

        var texto = JsonNode
            .Parse(JsonSerializer.Serialize(resumo, ServiceJsonOptions.Default))!
            .ToJsonString(Indentado);

        Snapshot.Conferir("Response.Irrigacoes.Resumo", texto + "\n");
    }

    private static void ConferirEvento(string nome, IntegrationEvent evento)
    {
        var mensagem = OutboxMessage.From(evento);
        var registro = new JsonObject
        {
            ["type"] = mensagem.Type,
            ["payload"] = JsonNode.Parse(mensagem.Payload),
        };

        Snapshot.Conferir(nome, registro.ToJsonString(Indentado) + "\n");
    }
}
