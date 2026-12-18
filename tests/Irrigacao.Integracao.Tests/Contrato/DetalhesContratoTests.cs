using System.Text.Json;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Json;

namespace Irrigacao.Integracao.Tests.Contrato;

public sealed class DetalhesContratoTests
{
    private static readonly JsonSerializerOptions Indentado = new(ServiceJsonOptions.Default)
    {
        WriteIndented = true,
    };

    [Fact]
    public void Detalhes_da_irrigacao_conferem_com_o_snapshot()
    {
        var detalhes = new Detalhes(
            Guid.Parse("3c9a1f2e-5b7d-4e8a-9f10-2b3c4d5e6f70"),
            "Pivô central",
            "Ativa",
            "NaoCredenciada",
            new Acoes(
                AlterarIdentificacao: new Acao(Disponivel: true, Habilitada: true),
                Remover: new Acao(Disponivel: true, Habilitada: true),
                Arquivar: new Acao(Disponivel: true, Habilitada: true),
                Restaurar: new Acao(Disponivel: false, Habilitada: false)
            )
        );

        Snapshot.Conferir(
            "Response.Irrigacoes.Detalhes",
            JsonSerializer.Serialize(detalhes, Indentado) + "\n"
        );
    }
}
