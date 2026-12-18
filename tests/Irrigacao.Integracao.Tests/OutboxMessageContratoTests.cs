using System.Text.Json;
using System.Text.Json.Nodes;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Integracao.Tests.Contrato;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests;

public sealed class OutboxMessageContratoTests(BancoDeTestes banco) : IClassFixture<BancoDeTestes>
{
    private static readonly JsonSerializerOptions Indentado = new() { WriteIndented = true };

    [Fact]
    public async Task Registro_do_outbox_do_evento_de_amostra_confere_com_o_snapshot()
    {
        var momento = new DateTimeOffset(2026, 3, 1, 12, 30, 15, TimeSpan.Zero);
        var evento = new AmostraCriada(momento)
        {
            Id = Guid.Parse("6f1c2b7e-3d4a-4b8e-9c1f-2a3b4c5d6e7f"),
            AmostraId = Guid.Parse("0a1b2c3d-4e5f-4a6b-8c7d-9e0f1a2b3c4d"),
            RegistradaEm = momento,
            Vazao = 12.75m,
            Situacao = SituacaoDaAmostra.Arquivada,
            Detalhe = new DetalheDaAmostra("Pivô central", 3),
        };
        await using (var contexto = banco.CriarContexto(contaId: null))
        {
            await new UnitOfWork<ContextoDeTeste>(contexto).Commit(
                [evento],
                CancellationToken.None
            );
        }

        await using var leitura = banco.CriarContexto(contaId: null);
        var mensagem = await leitura.Set<OutboxMessage>().SingleAsync(m => m.Id == evento.Id);
        var registro = new JsonObject
        {
            ["type"] = mensagem.Type,
            ["payload"] = JsonNode.Parse(mensagem.Payload),
        };

        Snapshot.Conferir(nameof(AmostraCriada), registro.ToJsonString(Indentado) + "\n");
    }
}
