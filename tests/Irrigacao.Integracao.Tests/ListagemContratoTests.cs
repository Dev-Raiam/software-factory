using System.Text.Json;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Integracao.Tests.Contrato;

namespace Irrigacao.Integracao.Tests;

public sealed class ListagemContratoTests
{
    private static readonly JsonSerializerOptions Indentado = new() { WriteIndented = true };

    [Fact]
    public void Item_da_listagem_de_irrigacoes_confere_com_o_snapshot()
    {
        var listagem = new Listagem(
            Guid.Parse("3c9d2e41-7a5b-4f60-8b1c-2d3e4f5a6b7c"),
            "Pivô Norte",
            "Arquivada",
            new DateTimeOffset(2026, 3, 1, 12, 30, 15, TimeSpan.Zero)
        );

        Snapshot.Conferir(
            nameof(Listagem),
            JsonSerializer
                .SerializeToNode(listagem, ServiceJsonOptions.Default)!
                .ToJsonString(Indentado) + "\n"
        );
    }
}
